using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WebMConverter.Dialogs;
using WebMConverter.Objects;
using static WebMConverter.Utility;

namespace WebMConverter
{
    public partial class BlurForm : Form
    {
        private enum DragMode
        {
            None,
            DrawNew,
            Move,
            ResizeTopLeft,
            ResizeTopRight,
            ResizeBottomLeft,
            ResizeBottomRight
        }

        private const int HandleHitRadius = 8;
        private const int MinBoxSize = 4;

        private readonly BlurFilter _inputFilter;
        private readonly List<BlurRegion> _regions = new List<BlurRegion>();

        public BlurFilter GeneratedFilter { get; private set; }

        private Size _videoResolution;
        private int _selectedIndex = -1;
        private bool _updatingUi;
        private bool _insidePicture;

        private DragMode _dragMode = DragMode.None;
        private Point _dragStartVideo;
        private Rectangle _dragStartBox;
        private Rectangle _pendingNewBox;

        public BlurForm()
        {
            InitializeComponent();
        }

        public BlurForm(BlurFilter filterToEdit) : this()
        {
            _inputFilter = filterToEdit;
        }

        private void BlurForm_Load(object sender, EventArgs e)
        {
            var mainForm = Owner as MainForm;
            if (mainForm != null && mainForm.SarCompensate)
            {
                _videoResolution = new Size(mainForm.SarWidth, mainForm.SarHeight);
            }
            else if (Program.VideoSource != null)
            {
                FFMSSharp.Frame frame = Program.VideoSource.GetFrame(0);
                _videoResolution = frame.EncodedResolution;
            }
            else
            {
                _videoResolution = Program.Resolution;
            }

            ConfigureTimeline(mainForm);
            ConfigureNumericBounds();
            WirePreviewEvents();

            if (_inputFilter != null)
            {
                foreach (BlurRegion region in _inputFilter.Regions)
                {
                    BlurRegion copy = region.Clone();
                    copy.ClampAndAlign(_videoResolution);
                    _regions.Add(copy);
                }
            }

            previewFrame.GeneratePreview(true);
            RefreshBoxList(_regions.Count > 0 ? 0 : -1);
            UpdateTimestampLabel();
        }

        private void ConfigureTimeline(MainForm mainForm)
        {
            int totalFrames = Math.Max(1, Program.VideoSource?.NumberOfFrames ?? 1);
            int minFrame = 0;
            int maxFrame = totalFrames - 1;

            bool advanced = mainForm != null && mainForm.boxAdvancedScripting.Checked;
            if (!advanced)
            {
                if (Filters.Trim != null)
                {
                    minFrame = Math.Max(0, Math.Min(maxFrame, Filters.Trim.TrimStart));
                    maxFrame = Math.Max(minFrame, Math.Min(maxFrame, Filters.Trim.TrimEnd));
                    trimTimingToolStripMenuItem.Enabled = true;
                }
                else if (Filters.MultipleTrim != null && Filters.MultipleTrim.Trims.Count > 0)
                {
                    minFrame = Math.Max(0, Math.Min(maxFrame, Filters.MultipleTrim.Trims[0].TrimStart));
                    maxFrame = Math.Max(minFrame, Math.Min(maxFrame, Filters.MultipleTrim.Trims[Filters.MultipleTrim.Trims.Count - 1].TrimEnd));
                    trimTimingToolStripMenuItem.Enabled = true;
                }
            }

            trackVideoTimeline.Maximum = maxFrame;
            trackVideoTimeline.Minimum = minFrame;
            trackVideoTimeline.TickFrequency = Math.Max(1, (maxFrame - minFrame) / 60);
            trackVideoTimeline.Value = minFrame;
            previewFrame.Frame = minFrame;
        }

        private void ConfigureNumericBounds()
        {
            int maxW = Math.Max(2, _videoResolution.Width);
            int maxH = Math.Max(2, _videoResolution.Height);
            int maxFrame = Math.Max(0, (Program.VideoSource?.NumberOfFrames ?? 1) - 1);

            numericX.Maximum = Math.Max(0, maxW - 2);
            numericY.Maximum = Math.Max(0, maxH - 2);
            numericWidth.Maximum = maxW;
            numericHeight.Maximum = maxH;
            numericStartFrame.Maximum = maxFrame;
            numericEndFrame.Maximum = maxFrame;
        }

        private void WirePreviewEvents()
        {
            previewFrame.Picture.Paint += previewPicture_Paint;
            previewFrame.Picture.MouseDown += previewPicture_MouseDown;
            previewFrame.Picture.MouseMove += previewPicture_MouseMove;
            previewFrame.Picture.MouseUp += previewPicture_MouseUp;
            previewFrame.Picture.MouseEnter += previewPicture_MouseEnter;
            previewFrame.Picture.MouseLeave += previewPicture_MouseLeave;
            trackVideoTimeline.MouseWheel += trackVideoTimeline_MouseWheel;
        }

        private BlurRegion SelectedRegion =>
            (_selectedIndex >= 0 && _selectedIndex < _regions.Count) ? _regions[_selectedIndex] : null;

        #region Coordinate Helpers

        private RectangleF VideoToPreviewRect(Rectangle videoRect)
        {
            float sx = (float)previewFrame.Picture.Width / Math.Max(1, _videoResolution.Width);
            float sy = (float)previewFrame.Picture.Height / Math.Max(1, _videoResolution.Height);
            return new RectangleF(videoRect.X * sx, videoRect.Y * sy, videoRect.Width * sx, videoRect.Height * sy);
        }

        private Point PreviewToVideoPoint(Point previewPt)
        {
            int pw = Math.Max(1, previewFrame.Picture.Width);
            int ph = Math.Max(1, previewFrame.Picture.Height);
            int vx = (int)Math.Round((double)previewPt.X * _videoResolution.Width / pw);
            int vy = (int)Math.Round((double)previewPt.Y * _videoResolution.Height / ph);
            return new Point(
                Math.Max(0, Math.Min(_videoResolution.Width, vx)),
                Math.Max(0, Math.Min(_videoResolution.Height, vy)));
        }

        private DragMode HitTestCorner(Point previewMouse, RectangleF previewRect)
        {
            float maxDistSq = HandleHitRadius * HandleHitRadius;
            var corners = new[]
            {
                new KeyValuePair<DragMode, PointF>(DragMode.ResizeTopLeft, new PointF(previewRect.Left, previewRect.Top)),
                new KeyValuePair<DragMode, PointF>(DragMode.ResizeTopRight, new PointF(previewRect.Right, previewRect.Top)),
                new KeyValuePair<DragMode, PointF>(DragMode.ResizeBottomLeft, new PointF(previewRect.Left, previewRect.Bottom)),
                new KeyValuePair<DragMode, PointF>(DragMode.ResizeBottomRight, new PointF(previewRect.Right, previewRect.Bottom))
            };

            DragMode bestMode = DragMode.None;
            float bestDistSq = float.MaxValue;
            foreach (var c in corners)
            {
                float dx = previewMouse.X - c.Value.X;
                float dy = previewMouse.Y - c.Value.Y;
                float distSq = dx * dx + dy * dy;
                if (distSq <= maxDistSq && distSq < bestDistSq)
                {
                    bestDistSq = distSq;
                    bestMode = c.Key;
                }
            }
            return bestMode;
        }

        private int HitTestRegionBody(Point previewMouse)
        {
            if (_selectedIndex >= 0 && _selectedIndex < _regions.Count)
            {
                if (VideoToPreviewRect(_regions[_selectedIndex].Bounds).Contains(previewMouse))
                    return _selectedIndex;
            }

            for (int i = _regions.Count - 1; i >= 0; i--)
            {
                if (i == _selectedIndex) continue;
                if (VideoToPreviewRect(_regions[i].Bounds).Contains(previewMouse))
                    return i;
            }

            return -1;
        }

        private bool IsRegionActiveAtFrame(BlurRegion region, int frame)
        {
            if (!region.UseFrameRange)
                return true;

            int min = Math.Min(region.StartFrame, region.EndFrame);
            int max = Math.Max(region.StartFrame, region.EndFrame);
            return frame >= min && frame <= max;
        }

        #endregion

        #region Preview Painting

        private void previewPicture_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Bitmap sourceBitmap = previewFrame.Picture.BackgroundImage as Bitmap;
            int currentFrame = previewFrame.Frame;

            for (int i = 0; i < _regions.Count; i++)
            {
                BlurRegion region = _regions[i];
                RectangleF rect = VideoToPreviewRect(region.Bounds);
                bool active = IsRegionActiveAtFrame(region, currentFrame);

                if (active && sourceBitmap != null)
                {
                    DrawPreviewBlurPatch(g, sourceBitmap, rect, region.Strength);
                }

                DrawRegionOverlay(g, rect, i, i == _selectedIndex, active);
            }

            if (_dragMode == DragMode.DrawNew && _pendingNewBox.Width >= 2 && _pendingNewBox.Height >= 2)
            {
                RectangleF pendingRect = VideoToPreviewRect(_pendingNewBox);
                if (sourceBitmap != null)
                {
                    DrawPreviewBlurPatch(g, sourceBitmap, pendingRect, (int)numericStrength.Value);
                }
                using (var pen = new Pen(Color.Cyan, 2f) { DashStyle = DashStyle.Dash })
                {
                    g.DrawRectangle(pen, pendingRect.X, pendingRect.Y, pendingRect.Width, pendingRect.Height);
                }
            }

            DrawCropMask(g);
        }

        private void DrawPreviewBlurPatch(Graphics g, Bitmap sourceBitmap, RectangleF previewRect, int strength)
        {
            Rectangle clipped = Rectangle.Intersect(
                Rectangle.Round(previewRect),
                new Rectangle(0, 0, sourceBitmap.Width, sourceBitmap.Height));

            if (clipped.Width < 2 || clipped.Height < 2)
                return;

            float factor = Math.Max(1.8f, strength / 1.4f);
            int downW = Math.Max(1, (int)Math.Round(clipped.Width / factor));
            int downH = Math.Max(1, (int)Math.Round(clipped.Height / factor));

            using (var tiny = new Bitmap(downW, downH))
            using (var tinyG = Graphics.FromImage(tiny))
            {
                tinyG.InterpolationMode = InterpolationMode.Bilinear;
                tinyG.PixelOffsetMode = PixelOffsetMode.Half;
                tinyG.DrawImage(sourceBitmap, new Rectangle(0, 0, downW, downH), clipped, GraphicsUnit.Pixel);

                GraphicsState state = g.Save();
                g.SetClip(previewRect);
                g.InterpolationMode = InterpolationMode.Bilinear;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(tiny, previewRect);
                g.Restore(state);
            }
        }

        private void DrawRegionOverlay(Graphics g, RectangleF rect, int index, bool isSelected, bool isActive)
        {
            if (isSelected)
            {
                using (var outerPen = new Pen(Color.FromArgb(180, Color.Black), 3f))
                using (var innerPen = new Pen(isActive ? Color.DeepSkyBlue : Color.Orange, 1.5f))
                {
                    if (!isActive) innerPen.DashStyle = DashStyle.Dash;
                    g.DrawRectangle(outerPen, rect.X, rect.Y, rect.Width, rect.Height);
                    g.DrawRectangle(innerPen, rect.X, rect.Y, rect.Width, rect.Height);
                }

                if (_insidePicture)
                {
                    const float handleSize = 7f;
                    var handles = new[]
                    {
                        new PointF(rect.Left, rect.Top),
                        new PointF(rect.Right, rect.Top),
                        new PointF(rect.Left, rect.Bottom),
                        new PointF(rect.Right, rect.Bottom)
                    };

                    using (var fillBrush = new SolidBrush(Color.White))
                    using (var borderPen = new Pen(Color.Black, 1f))
                    {
                        foreach (PointF h in handles)
                        {
                            float hx = h.X - handleSize / 2f;
                            float hy = h.Y - handleSize / 2f;
                            g.FillRectangle(fillBrush, hx, hy, handleSize, handleSize);
                            g.DrawRectangle(borderPen, hx, hy, handleSize, handleSize);
                        }
                    }
                }
            }
            else
            {
                using (var pen = new Pen(isActive ? Color.FromArgb(200, Color.White) : Color.FromArgb(140, Color.Gray), 1f))
                {
                    if (!isActive) pen.DashStyle = DashStyle.Dash;
                    g.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
                }
            }

            string badge = isActive ? $"#{index + 1}" : $"#{index + 1} (off)";
            using (var bgBrush = new SolidBrush(Color.FromArgb(160, Color.Black)))
            using (var textBrush = new SolidBrush(isSelected ? Color.DeepSkyBlue : Color.White))
            {
                SizeF textSize = g.MeasureString(badge, Font);
                float labelY = rect.Y >= textSize.Height + 2 ? rect.Y - textSize.Height - 1 : rect.Y + 2;
                float labelX = Math.Max(0, Math.Min(previewFrame.Picture.Width - textSize.Width, rect.X));
                g.FillRectangle(bgBrush, labelX, labelY, textSize.Width + 2, textSize.Height);
                g.DrawString(badge, Font, textBrush, labelX + 1, labelY);
            }
        }

        private void DrawCropMask(Graphics g)
        {
            if (Filters.Crop == null)
                return;

            RectangleF cropPercent = Filters.Crop.cropPercent;
            var maxW = previewFrame.Picture.Width;
            var maxH = previewFrame.Picture.Height;
            var x = cropPercent.X * maxW;
            var y = cropPercent.Y * maxH;
            var w = cropPercent.Width * maxW;
            var h = cropPercent.Height * maxH;

            using (var edgePen = new Pen(Color.White, 1f))
            using (var outsideBrush = new HatchBrush(HatchStyle.Percent50, Color.Transparent))
            {
                g.FillRectangle(outsideBrush, 0, 0, maxW, y);
                g.FillRectangle(outsideBrush, 0, y, x, h);
                g.FillRectangle(outsideBrush, x + w, y, maxW - (x + w), h);
                g.FillRectangle(outsideBrush, 0, y + h, maxW, maxH - (y + h));
                g.DrawRectangle(edgePen, x, y, w, h);
            }
        }

        #endregion

        #region Preview Mouse Interactions

        private void previewPicture_MouseEnter(object sender, EventArgs e)
        {
            _insidePicture = true;
            previewFrame.Picture.Invalidate();
        }

        private void previewPicture_MouseLeave(object sender, EventArgs e)
        {
            _insidePicture = false;
            if (_dragMode == DragMode.None)
                previewFrame.Picture.Cursor = Cursors.Default;
            previewFrame.Picture.Invalidate();
        }

        private void previewPicture_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            Point previewMouse = e.Location;
            BlurRegion selected = SelectedRegion;

            if (selected != null)
            {
                DragMode cornerMode = HitTestCorner(previewMouse, VideoToPreviewRect(selected.Bounds));
                if (cornerMode != DragMode.None)
                {
                    _dragMode = cornerMode;
                    _dragStartVideo = PreviewToVideoPoint(previewMouse);
                    _dragStartBox = selected.Bounds;
                    return;
                }
            }

            int hitIndex = HitTestRegionBody(previewMouse);
            if (hitIndex >= 0)
            {
                SelectBox(hitIndex);
                _dragMode = DragMode.Move;
                _dragStartVideo = PreviewToVideoPoint(previewMouse);
                _dragStartBox = _regions[hitIndex].Bounds;
                return;
            }

            _dragMode = DragMode.DrawNew;
            _dragStartVideo = PreviewToVideoPoint(previewMouse);
            _pendingNewBox = new Rectangle(_dragStartVideo.X, _dragStartVideo.Y, 0, 0);
            previewFrame.Picture.Invalidate();
        }

        private void previewPicture_MouseMove(object sender, MouseEventArgs e)
        {
            Point currentVideo = PreviewToVideoPoint(e.Location);

            if (_dragMode == DragMode.None)
            {
                UpdateHoverCursor(e.Location);
                return;
            }

            if (_dragMode == DragMode.DrawNew)
            {
                int x1 = Mod2(Math.Min(_dragStartVideo.X, currentVideo.X));
                int y1 = Mod2(Math.Min(_dragStartVideo.Y, currentVideo.Y));
                int x2 = Mod2(Math.Max(_dragStartVideo.X, currentVideo.X));
                int y2 = Mod2(Math.Max(_dragStartVideo.Y, currentVideo.Y));
                _pendingNewBox = new Rectangle(x1, y1, Math.Max(0, x2 - x1), Math.Max(0, y2 - y1));
                previewFrame.Picture.Invalidate();
                return;
            }

            BlurRegion region = SelectedRegion;
            if (region == null)
                return;

            if (_dragMode == DragMode.Move)
            {
                int dx = currentVideo.X - _dragStartVideo.X;
                int dy = currentVideo.Y - _dragStartVideo.Y;
                int newX = Mod2(Math.Max(0, Math.Min(_videoResolution.Width - _dragStartBox.Width, _dragStartBox.X + dx)));
                int newY = Mod2(Math.Max(0, Math.Min(_videoResolution.Height - _dragStartBox.Height, _dragStartBox.Y + dy)));
                region.X = newX;
                region.Y = newY;
            }
            else
            {
                ResizeRegionFromCorner(region, _dragMode, currentVideo);
            }

            SyncSelectedControlsFromRegion(region);
            UpdateSelectedListItemText();
            previewFrame.Picture.Invalidate();
        }

        private void previewPicture_MouseUp(object sender, MouseEventArgs e)
        {
            if (_dragMode == DragMode.None)
                return;

            if (_dragMode == DragMode.DrawNew)
            {
                if (_pendingNewBox.Width >= MinBoxSize && _pendingNewBox.Height >= MinBoxSize)
                {
                    int strength = (int)numericStrength.Value;
                    var newRegion = new BlurRegion(
                        _pendingNewBox.X,
                        _pendingNewBox.Y,
                        _pendingNewBox.Width,
                        _pendingNewBox.Height,
                        strength,
                        false,
                        trackVideoTimeline.Minimum,
                        trackVideoTimeline.Maximum);
                    newRegion.ClampAndAlign(_videoResolution);
                    _regions.Add(newRegion);
                    RefreshBoxList(_regions.Count - 1);
                }
                _pendingNewBox = Rectangle.Empty;
            }

            _dragMode = DragMode.None;
            UpdateHoverCursor(e.Location);
            previewFrame.Picture.Invalidate();
        }

        private void ResizeRegionFromCorner(BlurRegion region, DragMode mode, Point videoMouse)
        {
            int left = _dragStartBox.Left;
            int top = _dragStartBox.Top;
            int right = _dragStartBox.Right;
            int bottom = _dragStartBox.Bottom;

            int clampedX = Mod2(Math.Max(0, Math.Min(_videoResolution.Width, videoMouse.X)));
            int clampedY = Mod2(Math.Max(0, Math.Min(_videoResolution.Height, videoMouse.Y)));

            switch (mode)
            {
                case DragMode.ResizeTopLeft:
                    left = Math.Min(clampedX, right - MinBoxSize);
                    top = Math.Min(clampedY, bottom - MinBoxSize);
                    break;
                case DragMode.ResizeTopRight:
                    right = Math.Max(clampedX, left + MinBoxSize);
                    top = Math.Min(clampedY, bottom - MinBoxSize);
                    break;
                case DragMode.ResizeBottomLeft:
                    left = Math.Min(clampedX, right - MinBoxSize);
                    bottom = Math.Max(clampedY, top + MinBoxSize);
                    break;
                case DragMode.ResizeBottomRight:
                    right = Math.Max(clampedX, left + MinBoxSize);
                    bottom = Math.Max(clampedY, top + MinBoxSize);
                    break;
            }

            region.X = left;
            region.Y = top;
            region.Width = right - left;
            region.Height = bottom - top;
            region.ClampAndAlign(_videoResolution);
        }

        private void UpdateHoverCursor(Point previewMouse)
        {
            BlurRegion selected = SelectedRegion;
            if (selected != null)
            {
                DragMode corner = HitTestCorner(previewMouse, VideoToPreviewRect(selected.Bounds));
                if (corner == DragMode.ResizeTopLeft || corner == DragMode.ResizeBottomRight)
                {
                    previewFrame.Picture.Cursor = Cursors.SizeNWSE;
                    return;
                }
                if (corner == DragMode.ResizeTopRight || corner == DragMode.ResizeBottomLeft)
                {
                    previewFrame.Picture.Cursor = Cursors.SizeNESW;
                    return;
                }
            }

            previewFrame.Picture.Cursor = HitTestRegionBody(previewMouse) >= 0 ? Cursors.SizeAll : Cursors.Cross;
        }

        #endregion

        #region Sidebar List & Property Sync

        private string FormatRegionItem(int index, BlurRegion region)
        {
            string range = region.UseFrameRange ? $" [{region.StartFrame}-{region.EndFrame}]" : string.Empty;
            return $"#{index + 1}: {region.Width}x{region.Height} @ ({region.X},{region.Y}) S:{region.Strength}{range}";
        }

        private void RefreshBoxList(int selectIndex)
        {
            _updatingUi = true;
            try
            {
                listBoxBoxes.BeginUpdate();
                listBoxBoxes.Items.Clear();
                for (int i = 0; i < _regions.Count; i++)
                {
                    listBoxBoxes.Items.Add(FormatRegionItem(i, _regions[i]));
                }
                listBoxBoxes.EndUpdate();

                if (_regions.Count > 0)
                {
                    _selectedIndex = Math.Max(0, Math.Min(_regions.Count - 1, selectIndex));
                    listBoxBoxes.SelectedIndex = _selectedIndex;
                }
                else
                {
                    _selectedIndex = -1;
                }
            }
            finally
            {
                _updatingUi = false;
            }

            SyncSelectedControlsFromRegion(SelectedRegion);
            buttonConfirm.Enabled = _regions.Count > 0;
            previewFrame.Picture.Invalidate();
        }

        private void SelectBox(int index)
        {
            if (index == _selectedIndex || index < 0 || index >= _regions.Count)
                return;

            _updatingUi = true;
            try
            {
                _selectedIndex = index;
                listBoxBoxes.SelectedIndex = index;
            }
            finally
            {
                _updatingUi = false;
            }

            SyncSelectedControlsFromRegion(SelectedRegion);
            previewFrame.Picture.Invalidate();
        }

        private void UpdateSelectedListItemText()
        {
            if (_selectedIndex < 0 || _selectedIndex >= _regions.Count || _selectedIndex >= listBoxBoxes.Items.Count)
                return;

            string formatted = FormatRegionItem(_selectedIndex, _regions[_selectedIndex]);
            if (!Equals(listBoxBoxes.Items[_selectedIndex], formatted))
            {
                _updatingUi = true;
                try
                {
                    listBoxBoxes.Items[_selectedIndex] = formatted;
                }
                finally
                {
                    _updatingUi = false;
                }
            }
        }

        private void SyncSelectedControlsFromRegion(BlurRegion region)
        {
            _updatingUi = true;
            try
            {
                bool hasSelection = region != null;
                groupBoxSelected.Enabled = hasSelection;
                buttonDuplicateBox.Enabled = hasSelection;
                buttonRemoveBox.Enabled = hasSelection;

                if (!hasSelection)
                    return;

                numericX.Value = ClampDecimal(region.X, numericX);
                numericY.Value = ClampDecimal(region.Y, numericY);
                numericWidth.Value = ClampDecimal(region.Width, numericWidth);
                numericHeight.Value = ClampDecimal(region.Height, numericHeight);
                trackStrength.Value = Math.Max(trackStrength.Minimum, Math.Min(trackStrength.Maximum, region.Strength));
                numericStrength.Value = ClampDecimal(region.Strength, numericStrength);
                checkFrameRange.Checked = region.UseFrameRange;
                numericStartFrame.Value = ClampDecimal(region.StartFrame, numericStartFrame);
                numericEndFrame.Value = ClampDecimal(region.EndFrame, numericEndFrame);
                UpdateFrameRangeControlsEnabled(region.UseFrameRange);
            }
            finally
            {
                _updatingUi = false;
            }
        }

        private void UpdateFrameRangeControlsEnabled(bool enabled)
        {
            numericStartFrame.Enabled = enabled;
            numericEndFrame.Enabled = enabled;
            buttonSetStart.Enabled = enabled;
            buttonSetEnd.Enabled = enabled;
        }

        private static decimal ClampDecimal(int value, NumericUpDown control)
        {
            decimal d = value;
            if (d < control.Minimum) return control.Minimum;
            if (d > control.Maximum) return control.Maximum;
            return d;
        }

        private void listBoxBoxes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_updatingUi) return;

            _selectedIndex = listBoxBoxes.SelectedIndex;
            SyncSelectedControlsFromRegion(SelectedRegion);
            previewFrame.Picture.Invalidate();
        }

        private void buttonAddBox_Click(object sender, EventArgs e)
        {
            int w = Mod2(Math.Max(20, _videoResolution.Width / 5));
            int h = Mod2(Math.Max(20, _videoResolution.Height / 8));
            int offset = (_regions.Count * 20) % Math.Max(40, _videoResolution.Width / 3);
            int x = Mod2(Math.Max(0, Math.Min(_videoResolution.Width - w, (_videoResolution.Width - w) / 2 + offset)));
            int y = Mod2(Math.Max(0, Math.Min(_videoResolution.Height - h, (_videoResolution.Height - h) / 2 + offset)));

            var region = new BlurRegion(
                x, y, w, h,
                (int)numericStrength.Value,
                false,
                trackVideoTimeline.Minimum,
                trackVideoTimeline.Maximum);
            region.ClampAndAlign(_videoResolution);

            _regions.Add(region);
            RefreshBoxList(_regions.Count - 1);
        }

        private void buttonDuplicateBox_Click(object sender, EventArgs e)
        {
            BlurRegion selected = SelectedRegion;
            if (selected == null)
                return;

            BlurRegion copy = selected.Clone();
            copy.X += 20;
            copy.Y += 20;
            copy.ClampAndAlign(_videoResolution);
            _regions.Add(copy);
            RefreshBoxList(_regions.Count - 1);
        }

        private void buttonRemoveBox_Click(object sender, EventArgs e)
        {
            RemoveSelectedBox();
        }

        private void RemoveSelectedBox()
        {
            if (_selectedIndex < 0 || _selectedIndex >= _regions.Count)
                return;

            int removedIndex = _selectedIndex;
            _regions.RemoveAt(removedIndex);
            RefreshBoxList(Math.Min(removedIndex, _regions.Count - 1));
        }

        private void SelectedPropertyChanged(object sender, EventArgs e)
        {
            if (_updatingUi) return;

            BlurRegion region = SelectedRegion;
            if (region == null) return;

            region.X = (int)numericX.Value;
            region.Y = (int)numericY.Value;
            region.Width = (int)numericWidth.Value;
            region.Height = (int)numericHeight.Value;
            region.ClampAndAlign(_videoResolution);

            int start = (int)numericStartFrame.Value;
            int end = (int)numericEndFrame.Value;
            if (end < start)
            {
                if (ReferenceEquals(sender, numericStartFrame))
                    end = start;
                else
                    start = end;
            }
            region.StartFrame = start;
            region.EndFrame = end;

            SyncSelectedControlsFromRegion(region);
            UpdateSelectedListItemText();
            previewFrame.Picture.Invalidate();
        }

        private void trackStrength_ValueChanged(object sender, EventArgs e)
        {
            if (_updatingUi) return;

            _updatingUi = true;
            numericStrength.Value = trackStrength.Value;
            _updatingUi = false;

            ApplyStrength(trackStrength.Value);
        }

        private void numericStrength_ValueChanged(object sender, EventArgs e)
        {
            if (_updatingUi) return;

            _updatingUi = true;
            trackStrength.Value = (int)numericStrength.Value;
            _updatingUi = false;

            ApplyStrength((int)numericStrength.Value);
        }

        private void ApplyStrength(int strength)
        {
            BlurRegion region = SelectedRegion;
            if (region == null) return;

            region.Strength = strength;
            UpdateSelectedListItemText();
            previewFrame.Picture.Invalidate();
        }

        private void checkFrameRange_CheckedChanged(object sender, EventArgs e)
        {
            if (_updatingUi) return;

            BlurRegion region = SelectedRegion;
            if (region == null) return;

            region.UseFrameRange = checkFrameRange.Checked;
            if (region.UseFrameRange && region.StartFrame == 0 && region.EndFrame == 0)
            {
                region.StartFrame = trackVideoTimeline.Minimum;
                region.EndFrame = trackVideoTimeline.Maximum;
            }

            SyncSelectedControlsFromRegion(region);
            UpdateSelectedListItemText();
            previewFrame.Picture.Invalidate();
        }

        private void buttonSetStart_Click(object sender, EventArgs e)
        {
            BlurRegion region = SelectedRegion;
            if (region == null) return;

            region.StartFrame = previewFrame.Frame;
            if (region.EndFrame < region.StartFrame)
                region.EndFrame = region.StartFrame;

            SyncSelectedControlsFromRegion(region);
            UpdateSelectedListItemText();
            previewFrame.Picture.Invalidate();
        }

        private void buttonSetEnd_Click(object sender, EventArgs e)
        {
            BlurRegion region = SelectedRegion;
            if (region == null) return;

            region.EndFrame = previewFrame.Frame;
            if (region.StartFrame > region.EndFrame)
                region.StartFrame = region.EndFrame;

            SyncSelectedControlsFromRegion(region);
            UpdateSelectedListItemText();
            previewFrame.Picture.Invalidate();
        }

        #endregion

        #region Timeline, Menu, and Keyboard

        private void UpdateTimestampLabel()
        {
            if (Program.VideoSource == null)
            {
                labelTimeStamp.Text = $"00:00:00 ({previewFrame.Frame})";
                return;
            }

            labelTimeStamp.Text = $"{FrameToTimeStamp(trackVideoTimeline.Value)} ({trackVideoTimeline.Value})";
        }

        private void trackVideoTimeline_ValueChanged(object sender, EventArgs e)
        {
            previewFrame.Frame = trackVideoTimeline.Value;
            previewFrame.Refresh();
            UpdateTimestampLabel();
        }

        private void trackVideoTimeline_MouseWheel(object sender, MouseEventArgs e)
        {
            int modifier = e.Delta > 0 ? -1 : (e.Delta < 0 ? 1 : 0);
            if (modifier != 0)
                SetFrame(modifier, true);

            ((HandledMouseEventArgs)e).Handled = true;
        }

        private void trackVideoTimeline_KeyDown(object sender, KeyEventArgs e)
        {
            int modifier = e.KeyData == Keys.Left ? -1 : (e.KeyData == Keys.Right ? 1 : 0);
            if (modifier != 0)
            {
                SetFrame(modifier, true);
                e.Handled = true;
            }
        }

        private void SetFrame(int frame, bool modifier = false)
        {
            if (modifier)
                frame += trackVideoTimeline.Value;

            trackVideoTimeline.Value = Math.Max(trackVideoTimeline.Minimum, Math.Min(trackVideoTimeline.Maximum, frame));
        }

        private void startToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Filters.Trim != null)
                SetFrame(Filters.Trim.TrimStart);
            else if (Filters.MultipleTrim != null && Filters.MultipleTrim.Trims.Count > 0)
                SetFrame(Filters.MultipleTrim.Trims[0].TrimStart);
        }

        private void endToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Filters.Trim != null)
                SetFrame(Filters.Trim.TrimEnd);
            else if (Filters.MultipleTrim != null && Filters.MultipleTrim.Trims.Count > 0)
                SetFrame(Filters.MultipleTrim.Trims[Filters.MultipleTrim.Trims.Count - 1].TrimEnd);
        }

        private void frameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var dialog = new InputDialog<int>("Frame", previewFrame.Frame))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                    SetFrame(dialog.Value);
            }
        }

        private void timeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var dialog = new InputDialog<TimeSpan>("Time", FrameToTimeSpan(previewFrame.Frame)))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                    SetFrame(TimeSpanToFrame(dialog.Value));
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            Control active = ActiveControl;
            if (active is TextBoxBase || active?.Parent is NumericUpDown)
                return base.ProcessCmdKey(ref msg, keyData);

            if (active == trackVideoTimeline && (keyData == Keys.Left || keyData == Keys.Right))
                return base.ProcessCmdKey(ref msg, keyData);

            BlurRegion region = SelectedRegion;
            if (region == null)
                return base.ProcessCmdKey(ref msg, keyData);

            if (keyData == Keys.Delete)
            {
                RemoveSelectedBox();
                return true;
            }

            int step = keyData.HasFlag(Keys.Shift) ? 10 : 2;
            bool resize = keyData.HasFlag(Keys.Alt);
            Keys baseKey = keyData & Keys.KeyCode;

            switch (baseKey)
            {
                case Keys.Left:
                    if (resize) region.Width = Math.Max(MinBoxSize, region.Width - step);
                    else region.X -= step;
                    break;
                case Keys.Right:
                    if (resize) region.Width += step;
                    else region.X = Math.Min(_videoResolution.Width - region.Width, region.X + step);
                    break;
                case Keys.Up:
                    if (resize) region.Height = Math.Max(MinBoxSize, region.Height - step);
                    else region.Y -= step;
                    break;
                case Keys.Down:
                    if (resize) region.Height += step;
                    else region.Y = Math.Min(_videoResolution.Height - region.Height, region.Y + step);
                    break;
                default:
                    return base.ProcessCmdKey(ref msg, keyData);
            }

            region.ClampAndAlign(_videoResolution);
            SyncSelectedControlsFromRegion(region);
            UpdateSelectedListItemText();
            previewFrame.Picture.Invalidate();
            return true;
        }

        #endregion

        private void buttonConfirm_Click(object sender, EventArgs e)
        {
            if (_regions.Count == 0)
            {
                MessageBox.Show("Add at least one blur box before confirming.", "Blur", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            GeneratedFilter = new BlurFilter(_regions, _videoResolution);
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    public class BlurExecutionContext
    {
        public bool IsAvisynthPipeline { get; set; }
        public Size RawResolution { get; set; }
        public CropFilter Crop { get; set; }
        public ResizeFilter Resize { get; set; }
        public TrimFilter Trim { get; set; }
        public MultipleTrimFilter MultipleTrim { get; set; }
        public bool FixSubs { get; set; }
        public bool IsCropBarsActive { get; set; }
    }

    public class BlurFilter
    {
        public IReadOnlyList<BlurRegion> Regions { get; }
        public Size SourceResolution { get; }

        public BlurFilter(IEnumerable<BlurRegion> regions, Size sourceResolution)
        {
            Regions = regions.Select(r => r.Clone()).ToList().AsReadOnly();
            SourceResolution = sourceResolution;
        }

        private class ResolvedBox
        {
            public int X;
            public int Y;
            public int Width;
            public int Height;
            public int Strength;
            public string EnableExpr;
        }

        public string ToFFmpeg(BlurExecutionContext context)
        {
            if (Regions == null || Regions.Count == 0 || SourceResolution.Width < 2 || SourceResolution.Height < 2)
                return string.Empty;

            var resolved = new List<ResolvedBox>();
            foreach (BlurRegion region in Regions)
            {
                ResolvedBox box = ResolveRegion(region, context);
                if (box != null)
                    resolved.Add(box);
            }

            if (resolved.Count == 0)
                return string.Empty;

            var sb = new StringBuilder();
            int count = resolved.Count;

            sb.Append($"split={count + 1}[blur_main]");
            for (int i = 0; i < count; i++)
                sb.Append($"[blur_in{i}]");
            sb.Append(';');

            for (int i = 0; i < count; i++)
            {
                ResolvedBox box = resolved[i];
                sb.Append(
                    $"[blur_in{i}]crop={box.Width}:{box.Height}:{box.X}:{box.Y}," +
                    $"boxblur=lr='min({box.Strength},min(w,h)/2)':lp=2:cr='min({box.Strength},min(cw,ch)/2)':cp=2" +
                    $"[blur_out{i}];");
            }

            for (int i = 0; i < count; i++)
            {
                ResolvedBox box = resolved[i];
                string baseInput = i == 0 ? "[blur_main]" : $"[blur_tmp{i - 1}]";
                string outputPad = i == count - 1 ? string.Empty : $"[blur_tmp{i}]";
                string enable = string.IsNullOrEmpty(box.EnableExpr) ? string.Empty : $":enable='{box.EnableExpr}'";

                sb.Append($"{baseInput}[blur_out{i}]overlay={box.X}:{box.Y}{enable}{outputPad}");
                if (i < count - 1)
                    sb.Append(';');
            }

            return sb.ToString();
        }

        private ResolvedBox ResolveRegion(BlurRegion region, BlurExecutionContext context)
        {
            double x = region.X;
            double y = region.Y;
            double w = region.Width;
            double h = region.Height;
            int currentW = SourceResolution.Width;
            int currentH = SourceResolution.Height;

            if (context != null && context.IsAvisynthPipeline)
            {
                bool applyCrop = context.Crop != null && (context.FixSubs || !context.IsCropBarsActive);
                if (applyCrop)
                {
                    int cropX = context.Crop.Left;
                    int cropY = context.Crop.Top;
                    int cropW = currentW - context.Crop.Left + context.Crop.Right;
                    int cropH = currentH - context.Crop.Top + context.Crop.Bottom;

                    if (cropW <= 0 || cropH <= 0)
                        return null;

                    double ix1 = Math.Max(x, cropX);
                    double iy1 = Math.Max(y, cropY);
                    double ix2 = Math.Min(x + w, cropX + cropW);
                    double iy2 = Math.Min(y + h, cropY + cropH);

                    if (ix2 - ix1 < 2 || iy2 - iy1 < 2)
                        return null;

                    double scaleX = (double)context.Crop.finalWidth / cropW;
                    double scaleY = (double)context.Crop.finalHeight / cropH;

                    x = (ix1 - cropX) * scaleX;
                    y = (iy1 - cropY) * scaleY;
                    w = (ix2 - ix1) * scaleX;
                    h = (iy2 - iy1) * scaleY;
                    currentW = context.Crop.finalWidth;
                    currentH = context.Crop.finalHeight;
                }

                if (context.Resize != null && currentW > 0 && currentH > 0)
                {
                    double scaleX = (double)context.Resize.TargetWidth / currentW;
                    double scaleY = (double)context.Resize.TargetHeight / currentH;

                    x *= scaleX;
                    y *= scaleY;
                    w *= scaleX;
                    h *= scaleY;
                    currentW = context.Resize.TargetWidth;
                    currentH = context.Resize.TargetHeight;
                }
            }
            else if (context != null && context.RawResolution.Width >= 2 && context.RawResolution.Height >= 2 && context.RawResolution != SourceResolution)
            {
                double scaleX = (double)context.RawResolution.Width / currentW;
                double scaleY = (double)context.RawResolution.Height / currentH;

                x *= scaleX;
                y *= scaleY;
                w *= scaleX;
                h *= scaleY;
                currentW = context.RawResolution.Width;
                currentH = context.RawResolution.Height;
            }

            if (currentW < 2 || currentH < 2 || w < 2 || h < 2)
                return null;

            int finalX = Mod2(Math.Max(0, Math.Min(currentW - 2, (int)Math.Round(x))));
            int finalY = Mod2(Math.Max(0, Math.Min(currentH - 2, (int)Math.Round(y))));
            int finalW = Mod2(Math.Max(2, Math.Min(currentW - finalX, (int)Math.Round(w))));
            int finalH = Mod2(Math.Max(2, Math.Min(currentH - finalY, (int)Math.Round(h))));

            string enableExpr = null;
            if (region.UseFrameRange)
            {
                enableExpr = BuildEnableExpression(region, context);
                if (enableExpr == null)
                    return null;
            }

            return new ResolvedBox
            {
                X = finalX,
                Y = finalY,
                Width = finalW,
                Height = finalH,
                Strength = Math.Max(1, Math.Min(50, region.Strength)),
                EnableExpr = enableExpr
            };
        }

        private static string BuildEnableExpression(BlurRegion region, BlurExecutionContext context)
        {
            int start = Math.Min(region.StartFrame, region.EndFrame);
            int end = Math.Max(region.StartFrame, region.EndFrame);

            if (context != null && context.IsAvisynthPipeline)
            {
                if (context.MultipleTrim != null && context.MultipleTrim.Trims.Count > 0)
                {
                    int outOffset = 0;
                    var parts = new List<string>();
                    foreach (TrimFilter trim in context.MultipleTrim.Trims)
                    {
                        int segStart = Math.Max(start, trim.TrimStart);
                        int segEnd = Math.Min(end, trim.TrimEnd);
                        if (segStart <= segEnd)
                        {
                            int outStart = outOffset + (segStart - trim.TrimStart);
                            int outEnd = outOffset + (segEnd - trim.TrimStart);
                            parts.Add($"between(n,{outStart},{outEnd})");
                        }
                        outOffset += (trim.TrimEnd - trim.TrimStart + 1);
                    }

                    return parts.Count > 0 ? string.Join("+", parts) : null;
                }

                if (context.Trim != null)
                {
                    int segStart = Math.Max(start, context.Trim.TrimStart);
                    int segEnd = Math.Min(end, context.Trim.TrimEnd);
                    if (segStart > segEnd)
                        return null;

                    int outStart = segStart - context.Trim.TrimStart;
                    int outEnd = segEnd - context.Trim.TrimStart;
                    return $"between(n,{outStart},{outEnd})";
                }
            }

            return $"between(n,{start},{end})";
        }

        public override string ToString() => ToFFmpeg(null);
    }
}
