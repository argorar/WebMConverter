using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace WebMConverter
{
    static class VideoDownload
    {
        public static bool Enabled { get; private set; }

        public static void CheckEnabled()
        {
            String exePath = "Binaries//Win64//" + Program.yt_dl;
            if(File.Exists(exePath))
                Enabled = true;
            else
                Enabled = false;
        }

        /// <summary>
        /// Builds the yt-dlp -P argument for the target download directory, escaping trailing backslashes for Windows argv parsing.
        /// </summary>
        public static string BuildPathsArgument(string outputPath)
        {
            if (string.IsNullOrWhiteSpace(outputPath))
                return string.Empty;

            string trimmed = outputPath.Trim();
            string escaped = Regex.Replace(trimmed, @"(\\*)$", "$1$1");
            return $"-P \"{escaped}\" ";
        }

        /// <summary>
        /// Resolves the output path returned by a download dialog.
        /// </summary>
        public static string ResolveOutfilePath(string outfile, string outputPath)
        {
            if (string.IsNullOrEmpty(outfile))
                return string.Empty;

            if (Path.IsPathRooted(outfile) || string.IsNullOrWhiteSpace(outputPath))
                return outfile;

            return Path.Combine(outputPath, outfile);
        }
    }

    /// <summary>
    /// Tracks yt-dlp stdout lines to identify the first completed downloaded file across single-video and playlist downloads.
    /// </summary>
    class DownloadOutputTracker
    {
        private static readonly Regex PlaylistItemRegex = new Regex(@"^\[download\] Downloading item \d+", RegexOptions.Compiled);
        private static readonly Regex MergerRegex = new Regex(@"^\[(?:Merger|ffmpeg)\] Merging formats into ""(.+)""$", RegexOptions.Compiled);
        private static readonly Regex DestinationRegex = new Regex(@"^\[[^\]]+\] Destination: (.+)$", RegexOptions.Compiled);
        private static readonly Regex AlreadyDownloadedRegex = new Regex(@"^\[download\] (.+) has already been downloaded$", RegexOptions.Compiled);
        private static readonly Regex BracketIdRegex = new Regex(@"\[([^\[\]]+)\](?=\.[^.]+$)", RegexOptions.Compiled);

        private readonly object _syncLock = new object();
        private readonly List<string> _itemFiles = new List<string>();
        private string _currentItemFile;

        public void Reset()
        {
            lock (_syncLock)
            {
                _itemFiles.Clear();
                _currentItemFile = null;
            }
        }

        public void ProcessLine(string data)
        {
            if (string.IsNullOrWhiteSpace(data))
                return;

            lock (_syncLock)
            {
                if (PlaylistItemRegex.IsMatch(data))
                {
                    CommitCurrentItem();
                    return;
                }

                if (TryExtractFilePath(data, out string filePath))
                    _currentItemFile = filePath;
            }
        }

        public string ResolveFirstDownloadedFile(string outputPath)
        {
            lock (_syncLock)
            {
                CommitCurrentItem();

                foreach (string candidate in _itemFiles)
                {
                    string resolved = ResolveCandidate(candidate, outputPath);
                    if (!string.IsNullOrEmpty(resolved))
                        return resolved;
                }
            }

            return string.Empty;
        }

        private void CommitCurrentItem()
        {
            if (!string.IsNullOrEmpty(_currentItemFile))
            {
                _itemFiles.Add(_currentItemFile);
                _currentItemFile = null;
            }
        }

        private static bool TryExtractFilePath(string data, out string filePath)
        {
            Match match = MergerRegex.Match(data);
            if (!match.Success)
                match = DestinationRegex.Match(data);
            if (!match.Success)
                match = AlreadyDownloadedRegex.Match(data);

            if (match.Success)
            {
                filePath = match.Groups[1].Value.Trim();
                return !string.IsNullOrEmpty(filePath);
            }

            filePath = null;
            return false;
        }

        private static string ResolveCandidate(string candidate, string outputPath)
        {
            if (string.IsNullOrWhiteSpace(candidate))
                return string.Empty;

            if (File.Exists(candidate))
                return candidate;

            if (!Path.IsPathRooted(candidate) && !string.IsNullOrWhiteSpace(outputPath))
            {
                string combined = Path.Combine(outputPath, candidate);
                if (File.Exists(combined))
                    return combined;
            }

            // Fallback when stdout encoding alters non-ASCII characters in the title: match by [id] in target directory.
            Match idMatch = BracketIdRegex.Match(Path.GetFileName(candidate));
            if (idMatch.Success)
            {
                string searchDir = !string.IsNullOrWhiteSpace(outputPath) && Directory.Exists(outputPath)
                    ? outputPath
                    : ".";
                string idToken = $"[{idMatch.Groups[1].Value}]";
                string matched = Directory.GetFiles(searchDir)
                    .FirstOrDefault(f => Path.GetFileName(f).Contains(idToken));
                if (!string.IsNullOrEmpty(matched))
                    return matched;
            }

            return string.Empty;
        }
    }

    class YoutubeDL : Process
    {
        public YoutubeDL(string arguments)
        {
            StartInfo.FileName = "Binaries//Win64//" + Program.yt_dl;
            StartInfo.Arguments = arguments;
            StartInfo.RedirectStandardInput = true;
            StartInfo.RedirectStandardOutput = true;
            StartInfo.RedirectStandardError = true;
            StartInfo.UseShellExecute = false; //Required to redirect IO streams
            StartInfo.CreateNoWindow = true; //Hide console
            EnableRaisingEvents = true;
        }

        new public void Start()
        {
            Start(true);
        }

        public void Start(bool OutputReadLine)
        {
            base.Start();
            BeginErrorReadLine();
            if (OutputReadLine)
                BeginOutputReadLine();
        }
    }
}
