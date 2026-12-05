using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.XPath;
using Microsoft.WindowsAPICodePack.Taskbar;
using WebMConverter.Objects;

namespace WebMConverter.Components
{
    public class RifeStreamInfo
    {
        public double Duration { get; set; }
        public double SourceFps { get; set; }
        public bool HasAudio { get; set; }
    }

    public class RifeResult
    {
        public bool Success { get; set; }
        public bool Cancelled { get; set; }
        public string ErrorMessage { get; set; }
        public string InputArguments { get; set; }
        public bool HasAudio { get; set; }
    }

    public class RifeProcessor
    {
        private readonly object _processLock = new object();
        private string _workDir;
        private string _inputFramesDir;
        private string _outputFramesDir;
        private string _audioPath;
        private FFmpeg _pipeProcess;
        private FFmpeg _ffmpegExtractProcess;
        private Process _rifeProcess;
        private volatile bool _cancelled;

        public async Task<RifeResult> ProcessAsync(
            string inputFile,
            bool isAvisynth,
            RifeOptions options,
            double fallbackDuration,
            Action<string> log,
            Action<string> ffmpegProgressLine,
            Action<double> reportProgress)
        {
            _cancelled = false;
            _workDir = Path.Combine(Path.GetTempPath(), "WebMConverter_RIFE_" + Guid.NewGuid().ToString("N"));
            _inputFramesDir = Path.Combine(_workDir, "input");
            _outputFramesDir = Path.Combine(_workDir, "output");
            _audioPath = Path.Combine(_workDir, "audio.nut");

            Directory.CreateDirectory(_inputFramesDir);
            Directory.CreateDirectory(_outputFramesDir);

            try
            {
                log?.Invoke($"{Environment.NewLine}--- PROBING STREAM FOR RIFE ---");
                RifeStreamInfo streamInfo = await Task.Run(() => ProbeStreamInfo(inputFile, isAvisynth, fallbackDuration)).ConfigureAwait(false);
                if (_cancelled)
                    return new RifeResult { Cancelled = true };

                bool extractAudio = options.IncludeAudio && streamInfo.HasAudio;
                log?.Invoke($"{Environment.NewLine}--- EXTRACTING POST-AVISYNTH FRAMES ---");
                reportProgress?.Invoke(0);

                var extractResult = await ExtractFramesAsync(
                    inputFile,
                    isAvisynth,
                    extractAudio,
                    log,
                    ffmpegProgressLine).ConfigureAwait(false);

                if (_cancelled)
                    return new RifeResult { Cancelled = true };
                if (!extractResult.Success)
                    return extractResult;

                string[] inputPngs = Directory.GetFiles(_inputFramesDir, "*.png");
                int inputFrameCount = inputPngs.Length;
                if (inputFrameCount == 0)
                {
                    return new RifeResult
                    {
                        Success = false,
                        ErrorMessage = "No frames were extracted from the post-AviSynth stream."
                    };
                }

                double sourceFps = streamInfo.SourceFps;
                if (sourceFps <= 0 && streamInfo.Duration > 0)
                    sourceFps = inputFrameCount / streamInfo.Duration;
                if (sourceFps <= 0)
                    sourceFps = 24.0;

                if (inputFrameCount == 1)
                {
                    File.Copy(inputPngs[0], Path.Combine(_outputFramesDir, Path.GetFileName(inputPngs[0])), true);
                    log?.Invoke($"{Environment.NewLine}Only 1 frame detected; skipping RIFE interpolation.");
                }
                else
                {
                    int targetFrameCount = (int)Math.Round(inputFrameCount * (options.TargetFps / sourceFps));
                    if (targetFrameCount < 2)
                        targetFrameCount = 2;

                    log?.Invoke($"{Environment.NewLine}--- RUNNING RIFE INTERPOLATION ({Path.GetFileName(options.ModelPath)}) ---");
                    log?.Invoke($"{Environment.NewLine}Source: {inputFrameCount} frames @ {sourceFps.ToString("0.###", CultureInfo.InvariantCulture)} FPS -> Target: {targetFrameCount} frames @ {options.TargetFps.ToString("0.###", CultureInfo.InvariantCulture)} FPS");
                    reportProgress?.Invoke(0);

                    var rifeResult = await RunRifeExecutableAsync(
                        options,
                        targetFrameCount,
                        log,
                        reportProgress).ConfigureAwait(false);

                    if (_cancelled)
                        return new RifeResult { Cancelled = true };
                    if (!rifeResult.Success)
                        return rifeResult;
                }

                // Free extracted source frames immediately before encoding
                try
                {
                    if (Directory.Exists(_inputFramesDir))
                        Directory.Delete(_inputFramesDir, true);
                }
                catch
                {
                    // Best-effort intermediate cleanup
                }

                string[] outputPngs = Directory.GetFiles(_outputFramesDir, "*.png");
                Array.Sort(outputPngs, StringComparer.OrdinalIgnoreCase);
                if (outputPngs.Length == 0)
                {
                    return new RifeResult
                    {
                        Success = false,
                        ErrorMessage = "RIFE did not produce any output frames."
                    };
                }

                string firstName = Path.GetFileNameWithoutExtension(outputPngs[0]);
                int startNumber = 0;
                int.TryParse(firstName, NumberStyles.Integer, CultureInfo.InvariantCulture, out startNumber);
                string framePattern = Path.Combine(_outputFramesDir, $"%0{firstName.Length}d.png");
                string fpsStr = options.TargetFps.ToString(CultureInfo.InvariantCulture);

                string inputArgs = $@"-pattern_type sequence -framerate {fpsStr} -start_number {startNumber} -i ""{framePattern}""";
                bool hasExtractedAudio = extractAudio && File.Exists(_audioPath);
                if (hasExtractedAudio)
                    inputArgs += $@" -i ""{_audioPath}""";

                reportProgress?.Invoke(1.0);
                log?.Invoke($"{Environment.NewLine}--- RIFE INTERPOLATION COMPLETED ({outputPngs.Length} frames) ---");

                return new RifeResult
                {
                    Success = true,
                    InputArguments = inputArgs,
                    HasAudio = hasExtractedAudio
                };
            }
            catch (Exception ex)
            {
                if (_cancelled)
                    return new RifeResult { Cancelled = true };

                return new RifeResult
                {
                    Success = false,
                    ErrorMessage = $"RIFE pipeline failed: {ex.Message}"
                };
            }
        }

        private RifeStreamInfo ProbeStreamInfo(string inputFile, bool isAvisynth, double fallbackDuration)
        {
            var info = new RifeStreamInfo
            {
                Duration = fallbackDuration
            };

            string formatArg = isAvisynth ? "-f avisynth" : "";
            using (var prober = new FFprobe(inputFile, format: formatArg, argument: "-show_streams -show_format"))
            {
                string xml = prober.Probe();
                if (string.IsNullOrWhiteSpace(xml))
                    return info;

                using (var sr = new StringReader(xml))
                {
                    var doc = new XPathDocument(sr);
                    var nav = doc.CreateNavigator();

                    var formatNode = nav.SelectSingleNode("//ffprobe/format");
                    if (formatNode != null)
                    {
                        if (double.TryParse(formatNode.GetAttribute("duration", ""), NumberStyles.Float, CultureInfo.InvariantCulture, out double dur))
                        {
                            double start = 0;
                            double.TryParse(formatNode.GetAttribute("start_time", ""), NumberStyles.Float, CultureInfo.InvariantCulture, out start);
                            if (dur - start > 0)
                                info.Duration = dur - start;
                        }
                    }

                    var videoNode = nav.SelectSingleNode("//ffprobe/streams/stream[@codec_type='video']");
                    if (videoNode != null)
                    {
                        double fps = ParseFrameRate(videoNode.GetAttribute("r_frame_rate", ""));
                        if (fps <= 0)
                            fps = ParseFrameRate(videoNode.GetAttribute("avg_frame_rate", ""));
                        info.SourceFps = fps;

                        if (info.Duration <= 0 &&
                            double.TryParse(videoNode.GetAttribute("duration", ""), NumberStyles.Float, CultureInfo.InvariantCulture, out double vDur) &&
                            vDur > 0)
                        {
                            info.Duration = vDur;
                        }
                    }

                    var audioNode = nav.SelectSingleNode("//ffprobe/streams/stream[@codec_type='audio']");
                    info.HasAudio = audioNode != null;
                }
            }

            return info;
        }

        private static double ParseFrameRate(string rateText)
        {
            if (string.IsNullOrWhiteSpace(rateText))
                return 0;

            string[] parts = rateText.Split('/');
            if (parts.Length == 2 &&
                double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double num) &&
                double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double den) &&
                den > 0 && num > 0)
            {
                return num / den;
            }

            if (double.TryParse(rateText, NumberStyles.Float, CultureInfo.InvariantCulture, out double direct) && direct > 0)
                return direct;

            return 0;
        }

        private async Task<RifeResult> ExtractFramesAsync(
            string inputFile,
            bool isAvisynth,
            bool extractAudio,
            Action<string> log,
            Action<string> ffmpegProgressLine)
        {
            bool usePipe = isAvisynth && Environment.Is64BitOperatingSystem;
            bool useWin32 = isAvisynth && !usePipe;
            string fpsModeArg = useWin32 ? "-vsync 0" : "-fps_mode passthrough";

            string outputArgs = $@"-map 0:v:0 {fpsModeArg} -pix_fmt rgb24 -start_number 1 ""{_inputFramesDir}\%08d.png""";
            if (extractAudio)
                outputArgs += $@" -map 0:a:0 -c:a copy -f nut -y ""{_audioPath}""";

            FFmpeg extractProc;
            FFmpeg pipeProc = null;

            if (usePipe)
            {
                string proxyArgs = $@"-f avisynth -i ""{inputFile}"" -f nut -c copy -v error pipe:1";
                pipeProc = new FFmpeg(proxyArgs, true);
                extractProc = new FFmpeg($@"-f nut -i pipe:0 {outputArgs}", false);
            }
            else
            {
                string formatArg = isAvisynth ? "-f avisynth " : "";
                extractProc = new FFmpeg($@"{formatArg}-i ""{inputFile}"" {outputArgs}", useWin32);
            }

            lock (_processLock)
            {
                if (_cancelled)
                {
                    pipeProc?.Dispose();
                    extractProc.Dispose();
                    return new RifeResult { Cancelled = true };
                }
                _pipeProcess = pipeProc;
                _ffmpegExtractProcess = extractProc;
            }

            extractProc.ErrorDataReceived += (s, e) =>
            {
                if (e.Data == null || e.Data.Contains("AVOption"))
                    return;

                if (e.Data.StartsWith("frame="))
                    ffmpegProgressLine?.Invoke(e.Data);
                else
                    log?.Invoke(Environment.NewLine + e.Data);
            };
            extractProc.OutputDataReceived += (s, e) =>
            {
                if (e.Data != null && !e.Data.Contains("Codec") && !e.Data.Contains("[info]"))
                    log?.Invoke(Environment.NewLine + e.Data);
            };

            Task copyTask = null;
            if (pipeProc != null)
            {
                pipeProc.ErrorDataReceived += (s, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                        log?.Invoke(Environment.NewLine + e.Data);
                };
                pipeProc.Start(false);
                extractProc.Start();

                copyTask = Task.Run(() =>
                {
                    try
                    {
                        pipeProc.StandardOutput.BaseStream.CopyTo(extractProc.StandardInput.BaseStream);
                    }
                    catch
                    {
                        // Ignored if canceled or pipe broken
                    }
                    finally
                    {
                        try { extractProc.StandardInput.Close(); } catch { }
                    }
                });
            }
            else
            {
                extractProc.Start();
            }

            await Task.Run(() =>
            {
                extractProc.WaitForExit();
                pipeProc?.WaitForExit();
            }).ConfigureAwait(false);

            if (copyTask != null)
            {
                try { await copyTask.ConfigureAwait(false); } catch { }
            }

            int exitCode = extractProc.ExitCode;
            int pipeExitCode = pipeProc?.ExitCode ?? 0;

            lock (_processLock)
            {
                _pipeProcess = null;
                _ffmpegExtractProcess = null;
            }

            pipeProc?.Dispose();
            extractProc.Dispose();

            if (_cancelled)
                return new RifeResult { Cancelled = true };

            if (exitCode != 0)
            {
                return new RifeResult
                {
                    Success = false,
                    ErrorMessage = $"Frame extraction failed (ffmpeg.exe exited with code {exitCode})."
                };
            }

            if (pipeExitCode != 0)
            {
                return new RifeResult
                {
                    Success = false,
                    ErrorMessage = $"AviSynth proxy failed (ffmpeg.exe exited with code {pipeExitCode})."
                };
            }

            return new RifeResult { Success = true };
        }

        private async Task<RifeResult> RunRifeExecutableAsync(
            RifeOptions options,
            int targetFrameCount,
            Action<string> log,
            Action<double> reportProgress)
        {
            string exeDir = Path.GetDirectoryName(options.ExecutablePath);
            string modelArg = options.ModelPath;
            if (!string.IsNullOrEmpty(exeDir) &&
                options.ModelPath.StartsWith(exeDir, StringComparison.OrdinalIgnoreCase))
            {
                modelArg = options.ModelPath.Substring(exeDir.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            }

            var process = new Process();
            process.StartInfo.FileName = options.ExecutablePath;
            process.StartInfo.WorkingDirectory = exeDir;
            process.StartInfo.Arguments = $@"-i ""{_inputFramesDir}"" -o ""{_outputFramesDir}"" -m ""{modelArg}"" -n {targetFrameCount} -f %08d.png";
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;
            process.EnableRaisingEvents = true;

            lock (_processLock)
            {
                if (_cancelled)
                {
                    process.Dispose();
                    return new RifeResult { Cancelled = true };
                }
                _rifeProcess = process;
            }

            process.OutputDataReceived += (s, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    log?.Invoke(Environment.NewLine + e.Data);
            };
            process.ErrorDataReceived += (s, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    log?.Invoke(Environment.NewLine + e.Data);
            };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            using (var cts = new CancellationTokenSource())
            {
                var monitorTask = Task.Run(async () =>
                {
                    while (!cts.IsCancellationRequested)
                    {
                        try
                        {
                            if (Directory.Exists(_outputFramesDir))
                            {
                                int doneCount = Directory.GetFiles(_outputFramesDir, "*.png").Length;
                                double fraction = Math.Min(1.0, (double)doneCount / targetFrameCount);
                                reportProgress?.Invoke(fraction);
                            }
                            await Task.Delay(500, cts.Token).ConfigureAwait(false);
                        }
                        catch (OperationCanceledException)
                        {
                            break;
                        }
                        catch
                        {
                            // Best-effort progress polling
                        }
                    }
                });

                await Task.Run(() => process.WaitForExit()).ConfigureAwait(false);
                cts.Cancel();
                try { await monitorTask.ConfigureAwait(false); } catch { }
            }

            int exitCode = process.ExitCode;

            lock (_processLock)
            {
                _rifeProcess = null;
            }
            process.Dispose();

            if (_cancelled)
                return new RifeResult { Cancelled = true };

            if (exitCode != 0)
            {
                return new RifeResult
                {
                    Success = false,
                    ErrorMessage = $"{Path.GetFileName(options.ExecutablePath)} exited with code {exitCode}."
                };
            }

            return new RifeResult { Success = true };
        }

        public void Cancel()
        {
            _cancelled = true;
            lock (_processLock)
            {
                TryKill(_rifeProcess);
                TryKill(_pipeProcess);
                TryKill(_ffmpegExtractProcess);
            }
        }

        private static void TryKill(Process process)
        {
            if (process == null)
                return;

            try
            {
                if (!process.HasExited)
                    process.Kill();
            }
            catch
            {
                // Ignored if already exited or disposed
            }
        }

        public void Cleanup()
        {
            if (string.IsNullOrEmpty(_workDir))
                return;

            try
            {
                if (Directory.Exists(_workDir))
                    Directory.Delete(_workDir, true);
            }
            catch
            {
                // Best-effort cleanup
            }
        }

        public static async Task ExecuteForConverterAsync(
            Form dialog,
            RifeProcessor processor,
            string inputFile,
            bool isAvisynth,
            RifeOptions rifeOptions,
            double induration,
            string[] arguments,
            bool twopass,
            RichTextBox boxOutput,
            ProgressBar progressBar,
            PictureBox pictureStatus,
            ImageList statusImages,
            Button buttonCancel,
            TaskbarManager taskbarManager,
            Func<bool> isCancelled,
            Func<bool> isPanic,
            Action<string> parseAndUpdateProgress,
            Action prepareForEncode,
            Action markEnded,
            Action<string[]> startMultiPass,
            Action<string> startSinglePass)
        {
            taskbarManager.SetProgressState(TaskbarProgressBarState.Normal);

            RifeResult result = await processor.ProcessAsync(
                inputFile,
                isAvisynth,
                rifeOptions,
                induration,
                msg => SafeUi(dialog, isPanic, () => boxOutput.AppendText(msg)),
                line => SafeUi(dialog, isPanic, () => parseAndUpdateProgress(line)),
                fraction => SafeUi(dialog, isPanic, () =>
                {
                    int val = Math.Max(0, Math.Min(1000, (int)(fraction * 1000)));
                    progressBar.Value = val;
                    taskbarManager.SetProgressValue(val, 1000);
                }));

            if (isPanic() || dialog.IsDisposed)
                return;

            if (result.Cancelled || isCancelled())
            {
                boxOutput.AppendText($"{Environment.NewLine}{Environment.NewLine}Conversion cancelled.");
                taskbarManager.SetProgressState(TaskbarProgressBarState.Error);
                pictureStatus.BackgroundImage = statusImages.Images["Failure"];
                processor.Cleanup();
                buttonCancel.Text = "Close";
                buttonCancel.Enabled = true;
                markEnded();
                return;
            }

            if (!result.Success)
            {
                boxOutput.AppendText($"{Environment.NewLine}{Environment.NewLine}{result.ErrorMessage}");
                taskbarManager.SetProgressState(TaskbarProgressBarState.Error);
                pictureStatus.BackgroundImage = statusImages.Images["Failure"];
                processor.Cleanup();
                buttonCancel.Text = "Close";
                buttonCancel.Enabled = true;
                markEnded();
                return;
            }

            prepareForEncode();
            for (int i = 0; i < arguments.Length && i <= 1; i++)
            {
                if (arguments[i].Contains("vidstab") || arguments[i].Contains("[0]reverse[r];[0][r]concat,loop=2"))
                    continue;
                arguments[i] = $"{result.InputArguments} {arguments[i]}";
            }

            progressBar.Value = 0;
            taskbarManager.SetProgressState(TaskbarProgressBarState.Normal);

            if (twopass)
            {
                for (int i = 0; i < arguments.Length; i++)
                {
                    boxOutput.AppendText($"{Environment.NewLine}Arguments for pass {i + 1}: {arguments[i]}");
                    boxOutput.AppendText($"{Environment.NewLine}");
                }

                startMultiPass(arguments);
            }
            else
            {
                boxOutput.AppendText($"{Environment.NewLine}Arguments: {arguments[0]}");
                startSinglePass(arguments[0]);
            }
        }

        private static void SafeUi(Form dialog, Func<bool> isPanic, Action action)
        {
            if (isPanic() || dialog.IsDisposed || !dialog.IsHandleCreated)
                return;

            try
            {
                dialog.InvokeIfRequired(() =>
                {
                    if (!isPanic() && !dialog.IsDisposed)
                        action();
                });
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }
    }
}
