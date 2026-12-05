namespace WebMConverter
{
    partial class BlurForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.goToToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.trimTimingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.startToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.endToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.frameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.previewFrame = new WebMConverter.PreviewFrame();
            this.panelTimeline = new System.Windows.Forms.Panel();
            this.trackVideoTimeline = new System.Windows.Forms.TrackBar();
            this.labelTimeStamp = new System.Windows.Forms.Label();
            this.panelRight = new System.Windows.Forms.Panel();
            this.labelHelp = new System.Windows.Forms.Label();
            this.groupBoxSelected = new System.Windows.Forms.GroupBox();
            this.buttonSetEnd = new System.Windows.Forms.Button();
            this.buttonSetStart = new System.Windows.Forms.Button();
            this.numericEndFrame = new System.Windows.Forms.NumericUpDown();
            this.labelEndFrame = new System.Windows.Forms.Label();
            this.numericStartFrame = new System.Windows.Forms.NumericUpDown();
            this.labelStartFrame = new System.Windows.Forms.Label();
            this.checkFrameRange = new System.Windows.Forms.CheckBox();
            this.numericStrength = new System.Windows.Forms.NumericUpDown();
            this.trackStrength = new System.Windows.Forms.TrackBar();
            this.labelStrength = new System.Windows.Forms.Label();
            this.numericHeight = new System.Windows.Forms.NumericUpDown();
            this.labelH = new System.Windows.Forms.Label();
            this.numericWidth = new System.Windows.Forms.NumericUpDown();
            this.labelW = new System.Windows.Forms.Label();
            this.numericY = new System.Windows.Forms.NumericUpDown();
            this.labelY = new System.Windows.Forms.Label();
            this.numericX = new System.Windows.Forms.NumericUpDown();
            this.labelX = new System.Windows.Forms.Label();
            this.panelBoxButtons = new System.Windows.Forms.Panel();
            this.buttonRemoveBox = new System.Windows.Forms.Button();
            this.buttonDuplicateBox = new System.Windows.Forms.Button();
            this.buttonAddBox = new System.Windows.Forms.Button();
            this.listBoxBoxes = new System.Windows.Forms.ListBox();
            this.labelBoxesHeader = new System.Windows.Forms.Label();
            this.panelDialogButtons = new System.Windows.Forms.Panel();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonConfirm = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.panelTimeline.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackVideoTimeline)).BeginInit();
            this.panelRight.SuspendLayout();
            this.groupBoxSelected.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericEndFrame)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericStartFrame)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericStrength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackStrength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericHeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericX)).BeginInit();
            this.panelBoxButtons.SuspendLayout();
            this.panelDialogButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.goToToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1100, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // goToToolStripMenuItem
            // 
            this.goToToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.trimTimingToolStripMenuItem,
            this.frameToolStripMenuItem,
            this.timeToolStripMenuItem});
            this.goToToolStripMenuItem.Name = "goToToolStripMenuItem";
            this.goToToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.goToToolStripMenuItem.Text = "Preview";
            // 
            // trimTimingToolStripMenuItem
            // 
            this.trimTimingToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.startToolStripMenuItem,
            this.endToolStripMenuItem});
            this.trimTimingToolStripMenuItem.Enabled = false;
            this.trimTimingToolStripMenuItem.Name = "trimTimingToolStripMenuItem";
            this.trimTimingToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.trimTimingToolStripMenuItem.Text = "Trim timing...";
            // 
            // startToolStripMenuItem
            // 
            this.startToolStripMenuItem.Name = "startToolStripMenuItem";
            this.startToolStripMenuItem.Size = new System.Drawing.Size(98, 22);
            this.startToolStripMenuItem.Text = "Start";
            this.startToolStripMenuItem.Click += new System.EventHandler(this.startToolStripMenuItem_Click);
            // 
            // endToolStripMenuItem
            // 
            this.endToolStripMenuItem.Name = "endToolStripMenuItem";
            this.endToolStripMenuItem.Size = new System.Drawing.Size(98, 22);
            this.endToolStripMenuItem.Text = "End";
            this.endToolStripMenuItem.Click += new System.EventHandler(this.endToolStripMenuItem_Click);
            // 
            // frameToolStripMenuItem
            // 
            this.frameToolStripMenuItem.Name = "frameToolStripMenuItem";
            this.frameToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.frameToolStripMenuItem.Text = "Frame";
            this.frameToolStripMenuItem.Click += new System.EventHandler(this.frameToolStripMenuItem_Click);
            // 
            // timeToolStripMenuItem
            // 
            this.timeToolStripMenuItem.Name = "timeToolStripMenuItem";
            this.timeToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.timeToolStripMenuItem.Text = "Time";
            this.timeToolStripMenuItem.Click += new System.EventHandler(this.timeToolStripMenuItem_Click);
            // 
            // panelLeft
            // 
            this.panelLeft.Controls.Add(this.previewFrame);
            this.panelLeft.Controls.Add(this.panelTimeline);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLeft.Location = new System.Drawing.Point(0, 24);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(810, 656);
            this.panelLeft.TabIndex = 1;
            // 
            // previewFrame
            // 
            this.previewFrame.BackColor = System.Drawing.SystemColors.ControlDark;
            this.previewFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewFrame.Location = new System.Drawing.Point(0, 0);
            this.previewFrame.Name = "previewFrame";
            this.previewFrame.Size = new System.Drawing.Size(810, 608);
            this.previewFrame.TabIndex = 0;
            // 
            // panelTimeline
            // 
            this.panelTimeline.Controls.Add(this.trackVideoTimeline);
            this.panelTimeline.Controls.Add(this.labelTimeStamp);
            this.panelTimeline.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelTimeline.Location = new System.Drawing.Point(0, 608);
            this.panelTimeline.Name = "panelTimeline";
            this.panelTimeline.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.panelTimeline.Size = new System.Drawing.Size(810, 48);
            this.panelTimeline.TabIndex = 1;
            // 
            // trackVideoTimeline
            // 
            this.trackVideoTimeline.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trackVideoTimeline.Location = new System.Drawing.Point(4, 2);
            this.trackVideoTimeline.Name = "trackVideoTimeline";
            this.trackVideoTimeline.Size = new System.Drawing.Size(667, 44);
            this.trackVideoTimeline.TabIndex = 0;
            this.trackVideoTimeline.TickStyle = System.Windows.Forms.TickStyle.TopLeft;
            this.trackVideoTimeline.ValueChanged += new System.EventHandler(this.trackVideoTimeline_ValueChanged);
            this.trackVideoTimeline.KeyDown += new System.Windows.Forms.KeyEventHandler(this.trackVideoTimeline_KeyDown);
            // 
            // labelTimeStamp
            // 
            this.labelTimeStamp.Dock = System.Windows.Forms.DockStyle.Right;
            this.labelTimeStamp.Location = new System.Drawing.Point(671, 2);
            this.labelTimeStamp.Name = "labelTimeStamp";
            this.labelTimeStamp.Size = new System.Drawing.Size(135, 44);
            this.labelTimeStamp.TabIndex = 1;
            this.labelTimeStamp.Text = "00:00:00 (0)";
            this.labelTimeStamp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelRight
            // 
            this.panelRight.Controls.Add(this.labelHelp);
            this.panelRight.Controls.Add(this.groupBoxSelected);
            this.panelRight.Controls.Add(this.panelBoxButtons);
            this.panelRight.Controls.Add(this.listBoxBoxes);
            this.panelRight.Controls.Add(this.labelBoxesHeader);
            this.panelRight.Controls.Add(this.panelDialogButtons);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.Location = new System.Drawing.Point(810, 24);
            this.panelRight.Name = "panelRight";
            this.panelRight.Padding = new System.Windows.Forms.Padding(10);
            this.panelRight.Size = new System.Drawing.Size(290, 656);
            this.panelRight.TabIndex = 2;
            // 
            // labelHelp
            // 
            this.labelHelp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelHelp.ForeColor = System.Drawing.SystemColors.GrayText;
            this.labelHelp.Location = new System.Drawing.Point(10, 470);
            this.labelHelp.Name = "labelHelp";
            this.labelHelp.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.labelHelp.Size = new System.Drawing.Size(270, 140);
            this.labelHelp.TabIndex = 4;
            this.labelHelp.Text = "Drag on empty video area to draw a blur box.\r\nDrag inside a box to move; drag cor" +
    "ners to resize.\r\nArrows: move | Alt+Arrows: resize | Del: remove";
            // 
            // groupBoxSelected
            // 
            this.groupBoxSelected.Controls.Add(this.buttonSetEnd);
            this.groupBoxSelected.Controls.Add(this.buttonSetStart);
            this.groupBoxSelected.Controls.Add(this.numericEndFrame);
            this.groupBoxSelected.Controls.Add(this.labelEndFrame);
            this.groupBoxSelected.Controls.Add(this.numericStartFrame);
            this.groupBoxSelected.Controls.Add(this.labelStartFrame);
            this.groupBoxSelected.Controls.Add(this.checkFrameRange);
            this.groupBoxSelected.Controls.Add(this.numericStrength);
            this.groupBoxSelected.Controls.Add(this.trackStrength);
            this.groupBoxSelected.Controls.Add(this.labelStrength);
            this.groupBoxSelected.Controls.Add(this.numericHeight);
            this.groupBoxSelected.Controls.Add(this.labelH);
            this.groupBoxSelected.Controls.Add(this.numericWidth);
            this.groupBoxSelected.Controls.Add(this.labelW);
            this.groupBoxSelected.Controls.Add(this.numericY);
            this.groupBoxSelected.Controls.Add(this.labelY);
            this.groupBoxSelected.Controls.Add(this.numericX);
            this.groupBoxSelected.Controls.Add(this.labelX);
            this.groupBoxSelected.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxSelected.Enabled = false;
            this.groupBoxSelected.Location = new System.Drawing.Point(10, 200);
            this.groupBoxSelected.Name = "groupBoxSelected";
            this.groupBoxSelected.Size = new System.Drawing.Size(270, 270);
            this.groupBoxSelected.TabIndex = 3;
            this.groupBoxSelected.TabStop = false;
            this.groupBoxSelected.Text = "Selected Blur Box";
            // 
            // buttonSetEnd
            // 
            this.buttonSetEnd.Location = new System.Drawing.Point(198, 232);
            this.buttonSetEnd.Name = "buttonSetEnd";
            this.buttonSetEnd.Size = new System.Drawing.Size(60, 22);
            this.buttonSetEnd.TabIndex = 17;
            this.buttonSetEnd.Text = "Current";
            this.buttonSetEnd.UseVisualStyleBackColor = true;
            this.buttonSetEnd.Click += new System.EventHandler(this.buttonSetEnd_Click);
            // 
            // buttonSetStart
            // 
            this.buttonSetStart.Location = new System.Drawing.Point(198, 204);
            this.buttonSetStart.Name = "buttonSetStart";
            this.buttonSetStart.Size = new System.Drawing.Size(60, 22);
            this.buttonSetStart.TabIndex = 16;
            this.buttonSetStart.Text = "Current";
            this.buttonSetStart.UseVisualStyleBackColor = true;
            this.buttonSetStart.Click += new System.EventHandler(this.buttonSetStart_Click);
            // 
            // numericEndFrame
            // 
            this.numericEndFrame.Location = new System.Drawing.Point(94, 233);
            this.numericEndFrame.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numericEndFrame.Name = "numericEndFrame";
            this.numericEndFrame.Size = new System.Drawing.Size(96, 20);
            this.numericEndFrame.TabIndex = 15;
            this.numericEndFrame.ValueChanged += new System.EventHandler(this.SelectedPropertyChanged);
            // 
            // labelEndFrame
            // 
            this.labelEndFrame.AutoSize = true;
            this.labelEndFrame.Location = new System.Drawing.Point(12, 235);
            this.labelEndFrame.Name = "labelEndFrame";
            this.labelEndFrame.Size = new System.Drawing.Size(60, 13);
            this.labelEndFrame.TabIndex = 14;
            this.labelEndFrame.Text = "End frame:";
            // 
            // numericStartFrame
            // 
            this.numericStartFrame.Location = new System.Drawing.Point(94, 205);
            this.numericStartFrame.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numericStartFrame.Name = "numericStartFrame";
            this.numericStartFrame.Size = new System.Drawing.Size(96, 20);
            this.numericStartFrame.TabIndex = 13;
            this.numericStartFrame.ValueChanged += new System.EventHandler(this.SelectedPropertyChanged);
            // 
            // labelStartFrame
            // 
            this.labelStartFrame.AutoSize = true;
            this.labelStartFrame.Location = new System.Drawing.Point(12, 207);
            this.labelStartFrame.Name = "labelStartFrame";
            this.labelStartFrame.Size = new System.Drawing.Size(63, 13);
            this.labelStartFrame.TabIndex = 12;
            this.labelStartFrame.Text = "Start frame:";
            // 
            // checkFrameRange
            // 
            this.checkFrameRange.AutoSize = true;
            this.checkFrameRange.Location = new System.Drawing.Point(15, 178);
            this.checkFrameRange.Name = "checkFrameRange";
            this.checkFrameRange.Size = new System.Drawing.Size(121, 17);
            this.checkFrameRange.TabIndex = 11;
            this.checkFrameRange.Text = "Limit to frame range";
            this.checkFrameRange.UseVisualStyleBackColor = true;
            this.checkFrameRange.CheckedChanged += new System.EventHandler(this.checkFrameRange_CheckedChanged);
            // 
            // numericStrength
            // 
            this.numericStrength.Location = new System.Drawing.Point(198, 128);
            this.numericStrength.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numericStrength.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericStrength.Name = "numericStrength";
            this.numericStrength.Size = new System.Drawing.Size(60, 20);
            this.numericStrength.TabIndex = 10;
            this.numericStrength.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this.numericStrength.ValueChanged += new System.EventHandler(this.numericStrength_ValueChanged);
            // 
            // trackStrength
            // 
            this.trackStrength.Location = new System.Drawing.Point(12, 124);
            this.trackStrength.Maximum = 50;
            this.trackStrength.Minimum = 1;
            this.trackStrength.Name = "trackStrength";
            this.trackStrength.Size = new System.Drawing.Size(180, 45);
            this.trackStrength.TabIndex = 9;
            this.trackStrength.TickFrequency = 5;
            this.trackStrength.Value = 15;
            this.trackStrength.ValueChanged += new System.EventHandler(this.trackStrength_ValueChanged);
            // 
            // labelStrength
            // 
            this.labelStrength.AutoSize = true;
            this.labelStrength.Location = new System.Drawing.Point(12, 104);
            this.labelStrength.Name = "labelStrength";
            this.labelStrength.Size = new System.Drawing.Size(73, 13);
            this.labelStrength.TabIndex = 8;
            this.labelStrength.Text = "Blur strength:";
            // 
            // numericHeight
            // 
            this.numericHeight.Increment = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericHeight.Location = new System.Drawing.Point(174, 62);
            this.numericHeight.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericHeight.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericHeight.Name = "numericHeight";
            this.numericHeight.Size = new System.Drawing.Size(84, 20);
            this.numericHeight.TabIndex = 7;
            this.numericHeight.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericHeight.ValueChanged += new System.EventHandler(this.SelectedPropertyChanged);
            // 
            // labelH
            // 
            this.labelH.AutoSize = true;
            this.labelH.Location = new System.Drawing.Point(145, 64);
            this.labelH.Name = "labelH";
            this.labelH.Size = new System.Drawing.Size(18, 13);
            this.labelH.TabIndex = 6;
            this.labelH.Text = "H:";
            // 
            // numericWidth
            // 
            this.numericWidth.Increment = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericWidth.Location = new System.Drawing.Point(44, 62);
            this.numericWidth.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericWidth.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericWidth.Name = "numericWidth";
            this.numericWidth.Size = new System.Drawing.Size(84, 20);
            this.numericWidth.TabIndex = 5;
            this.numericWidth.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericWidth.ValueChanged += new System.EventHandler(this.SelectedPropertyChanged);
            // 
            // labelW
            // 
            this.labelW.AutoSize = true;
            this.labelW.Location = new System.Drawing.Point(12, 64);
            this.labelW.Name = "labelW";
            this.labelW.Size = new System.Drawing.Size(21, 13);
            this.labelW.TabIndex = 4;
            this.labelW.Text = "W:";
            // 
            // numericY
            // 
            this.numericY.Increment = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericY.Location = new System.Drawing.Point(174, 28);
            this.numericY.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericY.Name = "numericY";
            this.numericY.Size = new System.Drawing.Size(84, 20);
            this.numericY.TabIndex = 3;
            this.numericY.ValueChanged += new System.EventHandler(this.SelectedPropertyChanged);
            // 
            // labelY
            // 
            this.labelY.AutoSize = true;
            this.labelY.Location = new System.Drawing.Point(145, 30);
            this.labelY.Name = "labelY";
            this.labelY.Size = new System.Drawing.Size(17, 13);
            this.labelY.TabIndex = 2;
            this.labelY.Text = "Y:";
            // 
            // numericX
            // 
            this.numericX.Increment = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericX.Location = new System.Drawing.Point(44, 28);
            this.numericX.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericX.Name = "numericX";
            this.numericX.Size = new System.Drawing.Size(84, 20);
            this.numericX.TabIndex = 1;
            this.numericX.ValueChanged += new System.EventHandler(this.SelectedPropertyChanged);
            // 
            // labelX
            // 
            this.labelX.AutoSize = true;
            this.labelX.Location = new System.Drawing.Point(12, 30);
            this.labelX.Name = "labelX";
            this.labelX.Size = new System.Drawing.Size(17, 13);
            this.labelX.TabIndex = 0;
            this.labelX.Text = "X:";
            // 
            // panelBoxButtons
            // 
            this.panelBoxButtons.Controls.Add(this.buttonRemoveBox);
            this.panelBoxButtons.Controls.Add(this.buttonDuplicateBox);
            this.panelBoxButtons.Controls.Add(this.buttonAddBox);
            this.panelBoxButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBoxButtons.Location = new System.Drawing.Point(10, 164);
            this.panelBoxButtons.Name = "panelBoxButtons";
            this.panelBoxButtons.Padding = new System.Windows.Forms.Padding(0, 4, 0, 6);
            this.panelBoxButtons.Size = new System.Drawing.Size(270, 36);
            this.panelBoxButtons.TabIndex = 2;
            // 
            // buttonRemoveBox
            // 
            this.buttonRemoveBox.Enabled = false;
            this.buttonRemoveBox.Location = new System.Drawing.Point(186, 5);
            this.buttonRemoveBox.Name = "buttonRemoveBox";
            this.buttonRemoveBox.Size = new System.Drawing.Size(84, 25);
            this.buttonRemoveBox.TabIndex = 2;
            this.buttonRemoveBox.Text = "Remove";
            this.buttonRemoveBox.UseVisualStyleBackColor = true;
            this.buttonRemoveBox.Click += new System.EventHandler(this.buttonRemoveBox_Click);
            // 
            // buttonDuplicateBox
            // 
            this.buttonDuplicateBox.Enabled = false;
            this.buttonDuplicateBox.Location = new System.Drawing.Point(93, 5);
            this.buttonDuplicateBox.Name = "buttonDuplicateBox";
            this.buttonDuplicateBox.Size = new System.Drawing.Size(87, 25);
            this.buttonDuplicateBox.TabIndex = 1;
            this.buttonDuplicateBox.Text = "Duplicate";
            this.buttonDuplicateBox.UseVisualStyleBackColor = true;
            this.buttonDuplicateBox.Click += new System.EventHandler(this.buttonDuplicateBox_Click);
            // 
            // buttonAddBox
            // 
            this.buttonAddBox.Location = new System.Drawing.Point(0, 5);
            this.buttonAddBox.Name = "buttonAddBox";
            this.buttonAddBox.Size = new System.Drawing.Size(87, 25);
            this.buttonAddBox.TabIndex = 0;
            this.buttonAddBox.Text = "Add Box";
            this.buttonAddBox.UseVisualStyleBackColor = true;
            this.buttonAddBox.Click += new System.EventHandler(this.buttonAddBox_Click);
            // 
            // listBoxBoxes
            // 
            this.listBoxBoxes.Dock = System.Windows.Forms.DockStyle.Top;
            this.listBoxBoxes.FormattingEnabled = true;
            this.listBoxBoxes.Location = new System.Drawing.Point(10, 32);
            this.listBoxBoxes.Name = "listBoxBoxes";
            this.listBoxBoxes.Size = new System.Drawing.Size(270, 132);
            this.listBoxBoxes.TabIndex = 1;
            this.listBoxBoxes.SelectedIndexChanged += new System.EventHandler(this.listBoxBoxes_SelectedIndexChanged);
            // 
            // labelBoxesHeader
            // 
            this.labelBoxesHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelBoxesHeader.Location = new System.Drawing.Point(10, 10);
            this.labelBoxesHeader.Name = "labelBoxesHeader";
            this.labelBoxesHeader.Size = new System.Drawing.Size(270, 22);
            this.labelBoxesHeader.TabIndex = 0;
            this.labelBoxesHeader.Text = "Blur Boxes";
            this.labelBoxesHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelDialogButtons
            // 
            this.panelDialogButtons.Controls.Add(this.buttonCancel);
            this.panelDialogButtons.Controls.Add(this.buttonConfirm);
            this.panelDialogButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelDialogButtons.Location = new System.Drawing.Point(10, 610);
            this.panelDialogButtons.Name = "panelDialogButtons";
            this.panelDialogButtons.Size = new System.Drawing.Size(270, 36);
            this.panelDialogButtons.TabIndex = 5;
            // 
            // buttonCancel
            // 
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(102, 8);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(80, 26);
            this.buttonCancel.TabIndex = 0;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonConfirm
            // 
            this.buttonConfirm.Enabled = false;
            this.buttonConfirm.Location = new System.Drawing.Point(188, 8);
            this.buttonConfirm.Name = "buttonConfirm";
            this.buttonConfirm.Size = new System.Drawing.Size(82, 26);
            this.buttonConfirm.TabIndex = 1;
            this.buttonConfirm.Text = "Confirm";
            this.buttonConfirm.UseVisualStyleBackColor = true;
            this.buttonConfirm.Click += new System.EventHandler(this.buttonConfirm_Click);
            // 
            // BlurForm
            // 
            this.AcceptButton = this.buttonConfirm;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.ControlBox = false;
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(760, 480);
            this.Name = "BlurForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Blur";
            this.Load += new System.EventHandler(this.BlurForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.panelTimeline.ResumeLayout(false);
            this.panelTimeline.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackVideoTimeline)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.groupBoxSelected.ResumeLayout(false);
            this.groupBoxSelected.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericEndFrame)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericStartFrame)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericStrength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackStrength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericHeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericX)).BeginInit();
            this.panelBoxButtons.ResumeLayout(false);
            this.panelDialogButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem goToToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem trimTimingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem startToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem endToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem frameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem timeToolStripMenuItem;
        private System.Windows.Forms.Panel panelLeft;
        private PreviewFrame previewFrame;
        private System.Windows.Forms.Panel panelTimeline;
        private System.Windows.Forms.TrackBar trackVideoTimeline;
        private System.Windows.Forms.Label labelTimeStamp;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label labelBoxesHeader;
        private System.Windows.Forms.ListBox listBoxBoxes;
        private System.Windows.Forms.Panel panelBoxButtons;
        private System.Windows.Forms.Button buttonAddBox;
        private System.Windows.Forms.Button buttonDuplicateBox;
        private System.Windows.Forms.Button buttonRemoveBox;
        private System.Windows.Forms.GroupBox groupBoxSelected;
        private System.Windows.Forms.Label labelX;
        private System.Windows.Forms.NumericUpDown numericX;
        private System.Windows.Forms.Label labelY;
        private System.Windows.Forms.NumericUpDown numericY;
        private System.Windows.Forms.Label labelW;
        private System.Windows.Forms.NumericUpDown numericWidth;
        private System.Windows.Forms.Label labelH;
        private System.Windows.Forms.NumericUpDown numericHeight;
        private System.Windows.Forms.Label labelStrength;
        private System.Windows.Forms.TrackBar trackStrength;
        private System.Windows.Forms.NumericUpDown numericStrength;
        private System.Windows.Forms.CheckBox checkFrameRange;
        private System.Windows.Forms.Label labelStartFrame;
        private System.Windows.Forms.NumericUpDown numericStartFrame;
        private System.Windows.Forms.Label labelEndFrame;
        private System.Windows.Forms.NumericUpDown numericEndFrame;
        private System.Windows.Forms.Button buttonSetStart;
        private System.Windows.Forms.Button buttonSetEnd;
        private System.Windows.Forms.Label labelHelp;
        private System.Windows.Forms.Panel panelDialogButtons;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonConfirm;
    }
}
