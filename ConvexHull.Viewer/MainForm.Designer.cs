namespace ConvexHull.Viewer
{
    partial class MainForm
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
            this.pnlControls = new System.Windows.Forms.Panel();
            this.lblHelp = new System.Windows.Forms.Label();
            this.txtResults = new System.Windows.Forms.TextBox();
            this.btnCompare = new System.Windows.Forms.Button();
            this.chkScanlineFill = new System.Windows.Forms.CheckBox();
            this.chkNumbers = new System.Windows.Forms.CheckBox();
            this.chkAklToussaint = new System.Windows.Forms.CheckBox();
            this.chkDiameter = new System.Windows.Forms.CheckBox();
            this.grpCloud = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.nudSeed = new System.Windows.Forms.NumericUpDown();
            this.lblSeed = new System.Windows.Forms.Label();
            this.nudCount = new System.Windows.Forms.NumericUpDown();
            this.lblCount = new System.Windows.Forms.Label();
            this.cboDistribution = new System.Windows.Forms.ComboBox();
            this.lblDistribution = new System.Windows.Forms.Label();
            this.lblComplexity = new System.Windows.Forms.Label();
            this.lstAlgorithms = new System.Windows.Forms.ListBox();
            this.lblAlgorithm = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblMouse = new System.Windows.Forms.ToolStripStatusLabel();
            this.canvas = new ConvexHull.Viewer.HullCanvas();
            this.pnlControls.SuspendLayout();
            this.grpCloud.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlControls
            //
            this.pnlControls.Controls.Add(this.lblHelp);
            this.pnlControls.Controls.Add(this.txtResults);
            this.pnlControls.Controls.Add(this.btnCompare);
            this.pnlControls.Controls.Add(this.chkScanlineFill);
            this.pnlControls.Controls.Add(this.chkAklToussaint);
            this.pnlControls.Controls.Add(this.chkDiameter);
            this.pnlControls.Controls.Add(this.chkNumbers);
            this.pnlControls.Controls.Add(this.grpCloud);
            this.pnlControls.Controls.Add(this.lblComplexity);
            this.pnlControls.Controls.Add(this.lstAlgorithms);
            this.pnlControls.Controls.Add(this.lblAlgorithm);
            this.pnlControls.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlControls.Location = new System.Drawing.Point(0, 0);
            this.pnlControls.Name = "pnlControls";
            this.pnlControls.Size = new System.Drawing.Size(340, 678);
            this.pnlControls.TabIndex = 0;
            //
            // lblHelp
            //
            this.lblHelp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblHelp.AutoSize = true;
            this.lblHelp.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHelp.Location = new System.Drawing.Point(12, 630);
            this.lblHelp.Name = "lblHelp";
            this.lblHelp.Size = new System.Drawing.Size(262, 30);
            this.lblHelp.TabIndex = 10;
            this.lblHelp.Text = "Left click: add a point (at the end of the line)\r\nRight click: remove the nearest point";
            //
            // txtResults
            //
            this.txtResults.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtResults.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtResults.Location = new System.Drawing.Point(12, 467);
            this.txtResults.Multiline = true;
            this.txtResults.Name = "txtResults";
            this.txtResults.ReadOnly = true;
            this.txtResults.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResults.Size = new System.Drawing.Size(316, 151);
            this.txtResults.TabIndex = 9;
            this.txtResults.WordWrap = false;
            //
            // btnCompare
            //
            this.btnCompare.Location = new System.Drawing.Point(12, 431);
            this.btnCompare.Name = "btnCompare";
            this.btnCompare.Size = new System.Drawing.Size(155, 28);
            this.btnCompare.TabIndex = 7;
            this.btnCompare.Text = "Compare the algorithms";
            this.btnCompare.UseVisualStyleBackColor = true;
            this.btnCompare.Click += new System.EventHandler(this.btnCompare_Click);
            //
            // chkScanlineFill
            //
            this.chkScanlineFill.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkScanlineFill.Location = new System.Drawing.Point(173, 431);
            this.chkScanlineFill.Name = "chkScanlineFill";
            this.chkScanlineFill.Size = new System.Drawing.Size(155, 28);
            this.chkScanlineFill.TabIndex = 8;
            this.chkScanlineFill.Text = "Fill (ScanlineFill)";
            this.chkScanlineFill.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkScanlineFill.UseVisualStyleBackColor = true;
            this.chkScanlineFill.CheckedChanged += new System.EventHandler(this.chkScanlineFill_CheckedChanged);
            //
            // chkNumbers
            //
            this.chkNumbers.AutoSize = true;
            this.chkNumbers.Checked = true;
            this.chkNumbers.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkNumbers.Location = new System.Drawing.Point(14, 354);
            this.chkNumbers.Name = "chkNumbers";
            this.chkNumbers.Size = new System.Drawing.Size(185, 19);
            this.chkNumbers.TabIndex = 4;
            this.chkNumbers.Text = "Number the vertices of the hull";
            this.chkNumbers.UseVisualStyleBackColor = true;
            this.chkNumbers.CheckedChanged += new System.EventHandler(this.chkNumbers_CheckedChanged);
            //
            // chkAklToussaint
            //
            this.chkAklToussaint.AutoSize = true;
            this.chkAklToussaint.Location = new System.Drawing.Point(14, 379);
            this.chkAklToussaint.Name = "chkAklToussaint";
            this.chkAklToussaint.Size = new System.Drawing.Size(232, 19);
            this.chkAklToussaint.TabIndex = 5;
            this.chkAklToussaint.Text = "Akl-Toussaint filter before the algorithm";
            this.chkAklToussaint.UseVisualStyleBackColor = true;
            this.chkAklToussaint.CheckedChanged += new System.EventHandler(this.chkAklToussaint_CheckedChanged);
            //
            // chkDiameter
            //
            this.chkDiameter.AutoSize = true;
            this.chkDiameter.Location = new System.Drawing.Point(14, 404);
            this.chkDiameter.Name = "chkDiameter";
            this.chkDiameter.Size = new System.Drawing.Size(250, 19);
            this.chkDiameter.TabIndex = 6;
            this.chkDiameter.Text = "Diameter of the cloud (rotating calipers)";
            this.chkDiameter.UseVisualStyleBackColor = true;
            this.chkDiameter.CheckedChanged += new System.EventHandler(this.chkDiameter_CheckedChanged);
            //
            // grpCloud
            //
            this.grpCloud.Controls.Add(this.btnClear);
            this.grpCloud.Controls.Add(this.btnGenerate);
            this.grpCloud.Controls.Add(this.nudSeed);
            this.grpCloud.Controls.Add(this.lblSeed);
            this.grpCloud.Controls.Add(this.nudCount);
            this.grpCloud.Controls.Add(this.lblCount);
            this.grpCloud.Controls.Add(this.cboDistribution);
            this.grpCloud.Controls.Add(this.lblDistribution);
            this.grpCloud.Location = new System.Drawing.Point(12, 168);
            this.grpCloud.Name = "grpCloud";
            this.grpCloud.Size = new System.Drawing.Size(316, 176);
            this.grpCloud.TabIndex = 3;
            this.grpCloud.TabStop = false;
            this.grpCloud.Text = "Point cloud";
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(163, 136);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(141, 28);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // btnGenerate
            //
            this.btnGenerate.Location = new System.Drawing.Point(12, 136);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(141, 28);
            this.btnGenerate.TabIndex = 6;
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            //
            // nudSeed
            //
            this.nudSeed.Location = new System.Drawing.Point(110, 102);
            this.nudSeed.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudSeed.Name = "nudSeed";
            this.nudSeed.Size = new System.Drawing.Size(194, 23);
            this.nudSeed.TabIndex = 5;
            this.nudSeed.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // lblSeed
            //
            this.lblSeed.AutoSize = true;
            this.lblSeed.Location = new System.Drawing.Point(12, 104);
            this.lblSeed.Name = "lblSeed";
            this.lblSeed.Size = new System.Drawing.Size(32, 15);
            this.lblSeed.TabIndex = 4;
            this.lblSeed.Text = "Seed";
            //
            // nudCount
            //
            this.nudCount.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudCount.Location = new System.Drawing.Point(110, 72);
            this.nudCount.Maximum = new decimal(new int[] {
            20000,
            0,
            0,
            0});
            this.nudCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCount.Name = "nudCount";
            this.nudCount.Size = new System.Drawing.Size(194, 23);
            this.nudCount.TabIndex = 3;
            this.nudCount.ThousandsSeparator = true;
            this.nudCount.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(12, 74);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(40, 15);
            this.lblCount.TabIndex = 2;
            this.lblCount.Text = "Points";
            //
            // cboDistribution
            //
            this.cboDistribution.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDistribution.FormattingEnabled = true;
            this.cboDistribution.Location = new System.Drawing.Point(12, 40);
            this.cboDistribution.Name = "cboDistribution";
            this.cboDistribution.Size = new System.Drawing.Size(292, 23);
            this.cboDistribution.TabIndex = 1;
            this.cboDistribution.SelectedIndexChanged += new System.EventHandler(this.cboDistribution_SelectedIndexChanged);
            //
            // lblDistribution
            //
            this.lblDistribution.AutoSize = true;
            this.lblDistribution.Location = new System.Drawing.Point(12, 22);
            this.lblDistribution.Name = "lblDistribution";
            this.lblDistribution.Size = new System.Drawing.Size(70, 15);
            this.lblDistribution.TabIndex = 0;
            this.lblDistribution.Text = "Distribution";
            //
            // lblComplexity
            //
            this.lblComplexity.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblComplexity.Location = new System.Drawing.Point(12, 124);
            this.lblComplexity.Name = "lblComplexity";
            this.lblComplexity.Size = new System.Drawing.Size(316, 36);
            this.lblComplexity.TabIndex = 2;
            //
            // lstAlgorithms
            //
            this.lstAlgorithms.FormattingEnabled = true;
            this.lstAlgorithms.IntegralHeight = false;
            this.lstAlgorithms.ItemHeight = 15;
            this.lstAlgorithms.Location = new System.Drawing.Point(12, 32);
            this.lstAlgorithms.Name = "lstAlgorithms";
            this.lstAlgorithms.Size = new System.Drawing.Size(316, 86);
            this.lstAlgorithms.TabIndex = 1;
            this.lstAlgorithms.SelectedIndexChanged += new System.EventHandler(this.lstAlgorithms_SelectedIndexChanged);
            //
            // lblAlgorithm
            //
            this.lblAlgorithm.AutoSize = true;
            this.lblAlgorithm.Location = new System.Drawing.Point(12, 12);
            this.lblAlgorithm.Name = "lblAlgorithm";
            this.lblAlgorithm.Size = new System.Drawing.Size(61, 15);
            this.lblAlgorithm.TabIndex = 0;
            this.lblAlgorithm.Text = "Algorithm";
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblMouse});
            this.statusStrip.Location = new System.Drawing.Point(0, 678);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1184, 22);
            this.statusStrip.TabIndex = 2;
            //
            // lblStatus
            //
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(1109, 17);
            this.lblStatus.Spring = true;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMouse
            //
            this.lblMouse.Name = "lblMouse";
            this.lblMouse.Size = new System.Drawing.Size(60, 17);
            //
            // canvas
            //
            this.canvas.BackColor = System.Drawing.Color.White;
            this.canvas.Cursor = System.Windows.Forms.Cursors.Cross;
            this.canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvas.Location = new System.Drawing.Point(340, 0);
            this.canvas.Name = "canvas";
            this.canvas.Size = new System.Drawing.Size(844, 678);
            this.canvas.TabIndex = 1;
            this.canvas.MouseClick += new System.Windows.Forms.MouseEventHandler(this.canvas_MouseClick);
            this.canvas.MouseLeave += new System.EventHandler(this.canvas_MouseLeave);
            this.canvas.MouseMove += new System.Windows.Forms.MouseEventHandler(this.canvas_MouseMove);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 700);
            this.Controls.Add(this.canvas);
            this.Controls.Add(this.pnlControls);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Convex hull 2D";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlControls.ResumeLayout(false);
            this.pnlControls.PerformLayout();
            this.grpCloud.ResumeLayout(false);
            this.grpCloud.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlControls;
        private System.Windows.Forms.Label lblAlgorithm;
        private System.Windows.Forms.ListBox lstAlgorithms;
        private System.Windows.Forms.Label lblComplexity;
        private System.Windows.Forms.GroupBox grpCloud;
        private System.Windows.Forms.Label lblDistribution;
        private System.Windows.Forms.ComboBox cboDistribution;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.NumericUpDown nudCount;
        private System.Windows.Forms.Label lblSeed;
        private System.Windows.Forms.NumericUpDown nudSeed;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.CheckBox chkNumbers;
        private System.Windows.Forms.CheckBox chkAklToussaint;
        private System.Windows.Forms.CheckBox chkDiameter;
        private System.Windows.Forms.Button btnCompare;
        private System.Windows.Forms.CheckBox chkScanlineFill;
        private System.Windows.Forms.TextBox txtResults;
        private System.Windows.Forms.Label lblHelp;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblMouse;
        private HullCanvas canvas;
    }
}
