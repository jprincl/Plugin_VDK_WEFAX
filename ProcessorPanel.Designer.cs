namespace SDRSharp.WEFAX
{
    partial class ProcessorPanel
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            enableCheckBox = new System.Windows.Forms.CheckBox();
            statusLabel = new System.Windows.Forms.Label();
            startButton = new System.Windows.Forms.Button();
            stopButton = new System.Windows.Forms.Button();
            resetButton = new System.Windows.Forms.Button();
            imageButton = new System.Windows.Forms.Button();
            actionsTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            lpmCaptionLabel = new System.Windows.Forms.Label();
            lpmComboBox = new SDRSharp.PanView.DoubleBufferedComboBox();
            iocCaptionLabel = new System.Windows.Forms.Label();
            iocComboBox = new SDRSharp.PanView.DoubleBufferedComboBox();
            autoSlantCheckBox = new System.Windows.Forms.CheckBox();
            slantCaptionLabel = new System.Windows.Forms.Label();
            slantLabel = new System.Windows.Forms.Label();
            slantResetButton = new System.Windows.Forms.Button();
            slantValueTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            slantTrackBar = new SDRSharp.PanView.DoubleBufferedTrackBar();
            shiftCaptionLabel = new System.Windows.Forms.Label();
            shiftLabel = new System.Windows.Forms.Label();
            shiftResetButton = new System.Windows.Forms.Button();
            shiftValueTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            shiftTrackBar = new SDRSharp.PanView.DoubleBufferedTrackBar();
            folderButton = new System.Windows.Forms.Button();
            folderLabel = new System.Windows.Forms.Label();
            mainTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            refreshTimer = new System.Windows.Forms.Timer(components);
            toolTip = new System.Windows.Forms.ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)slantTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)shiftTrackBar).BeginInit();
            actionsTableLayoutPanel.SuspendLayout();
            slantValueTableLayoutPanel.SuspendLayout();
            shiftValueTableLayoutPanel.SuspendLayout();
            mainTableLayoutPanel.SuspendLayout();
            SuspendLayout();
            //
            // enableCheckBox
            //
            enableCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            enableCheckBox.AutoSize = true;
            enableCheckBox.Margin = new System.Windows.Forms.Padding(3);
            enableCheckBox.Name = "enableCheckBox";
            enableCheckBox.TabIndex = 0;
            enableCheckBox.Text = "Enabled";
            enableCheckBox.CheckedChanged += enableCheckBox_ValueChanged;
            //
            // statusLabel
            //
            statusLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            statusLabel.AutoSize = true;
            statusLabel.Margin = new System.Windows.Forms.Padding(3);
            statusLabel.Name = "statusLabel";
            statusLabel.TabIndex = 1;
            statusLabel.Text = "Off";
            statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // startButton
            //
            startButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            startButton.FlatAppearance.BorderSize = 0;
            startButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            startButton.Margin = new System.Windows.Forms.Padding(3);
            startButton.Name = "startButton";
            startButton.Size = new System.Drawing.Size(40, 40);
            startButton.TabIndex = 0;
            startButton.Text = "";
            startButton.Click += startButton_Click;
            //
            // stopButton
            //
            stopButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            stopButton.FlatAppearance.BorderSize = 0;
            stopButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            stopButton.Margin = new System.Windows.Forms.Padding(3);
            stopButton.Name = "stopButton";
            stopButton.Size = new System.Drawing.Size(40, 40);
            stopButton.TabIndex = 1;
            stopButton.Text = "";
            stopButton.Click += stopButton_Click;
            //
            // resetButton
            //
            resetButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            resetButton.FlatAppearance.BorderSize = 0;
            resetButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resetButton.Margin = new System.Windows.Forms.Padding(3);
            resetButton.Name = "resetButton";
            resetButton.Size = new System.Drawing.Size(40, 40);
            resetButton.TabIndex = 2;
            resetButton.Text = "";
            resetButton.Click += resetButton_Click;
            //
            // imageButton
            //
            imageButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            imageButton.FlatAppearance.BorderSize = 0;
            imageButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            imageButton.Margin = new System.Windows.Forms.Padding(3);
            imageButton.Name = "imageButton";
            imageButton.Size = new System.Drawing.Size(40, 40);
            imageButton.TabIndex = 3;
            imageButton.Text = "";
            imageButton.Click += imageButton_Click;
            //
            // actionsTableLayoutPanel
            //
            actionsTableLayoutPanel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            actionsTableLayoutPanel.AutoSize = true;
            actionsTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            actionsTableLayoutPanel.ColumnCount = 4;
            actionsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            actionsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            actionsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            actionsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            actionsTableLayoutPanel.Controls.Add(startButton, 0, 0);
            actionsTableLayoutPanel.Controls.Add(stopButton, 1, 0);
            actionsTableLayoutPanel.Controls.Add(resetButton, 2, 0);
            actionsTableLayoutPanel.Controls.Add(imageButton, 3, 0);
            mainTableLayoutPanel.SetColumnSpan(actionsTableLayoutPanel, 2);
            actionsTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            actionsTableLayoutPanel.Name = "actionsTableLayoutPanel";
            actionsTableLayoutPanel.RowCount = 1;
            actionsTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            actionsTableLayoutPanel.TabIndex = 2;
            //
            // lpmCaptionLabel
            //
            lpmCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lpmCaptionLabel.AutoSize = true;
            lpmCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            lpmCaptionLabel.Name = "lpmCaptionLabel";
            lpmCaptionLabel.TabIndex = 3;
            lpmCaptionLabel.Text = "Speed (LPM)";
            lpmCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lpmComboBox
            //
            lpmComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lpmComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            lpmComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            lpmComboBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            lpmComboBox.Margin = new System.Windows.Forms.Padding(3);
            lpmComboBox.Name = "lpmComboBox";
            lpmComboBox.Size = new System.Drawing.Size(60, 28);
            lpmComboBox.TabIndex = 4;
            lpmComboBox.SelectedIndexChanged += lpmComboBox_SelectedIndexChanged;
            //
            // iocCaptionLabel
            //
            iocCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            iocCaptionLabel.AutoSize = true;
            iocCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            iocCaptionLabel.Name = "iocCaptionLabel";
            iocCaptionLabel.TabIndex = 5;
            iocCaptionLabel.Text = "Manual IOC";
            iocCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // iocComboBox
            //
            iocComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            iocComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            iocComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            iocComboBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            iocComboBox.Margin = new System.Windows.Forms.Padding(3);
            iocComboBox.Name = "iocComboBox";
            iocComboBox.Size = new System.Drawing.Size(60, 28);
            iocComboBox.TabIndex = 6;
            iocComboBox.SelectedIndexChanged += iocComboBox_SelectedIndexChanged;
            //
            // autoSlantCheckBox
            //
            autoSlantCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            autoSlantCheckBox.AutoSize = true;
            mainTableLayoutPanel.SetColumnSpan(autoSlantCheckBox, 2);
            autoSlantCheckBox.Margin = new System.Windows.Forms.Padding(3);
            autoSlantCheckBox.Name = "autoSlantCheckBox";
            autoSlantCheckBox.TabIndex = 7;
            autoSlantCheckBox.Text = "Auto Slant";
            autoSlantCheckBox.CheckedChanged += autoSlantCheckBox_CheckedChanged;
            //
            // slantCaptionLabel
            //
            slantCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            slantCaptionLabel.AutoSize = true;
            slantCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            slantCaptionLabel.Name = "slantCaptionLabel";
            slantCaptionLabel.TabIndex = 8;
            slantCaptionLabel.Text = "Manual Slant";
            //
            // slantLabel
            //
            slantLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            slantLabel.AutoSize = true;
            slantLabel.Margin = new System.Windows.Forms.Padding(3);
            slantLabel.Name = "slantLabel";
            slantLabel.TabIndex = 0;
            slantLabel.Text = "0.0 ppm";
            slantLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // slantResetButton
            //
            slantResetButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            slantResetButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            slantResetButton.FlatAppearance.BorderSize = 0;
            slantResetButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            slantResetButton.Margin = new System.Windows.Forms.Padding(3);
            slantResetButton.Name = "slantResetButton";
            slantResetButton.Size = new System.Drawing.Size(30, 30);
            slantResetButton.TabIndex = 1;
            slantResetButton.Text = "";
            slantResetButton.Click += slantResetButton_Click;
            //
            // slantValueTableLayoutPanel
            //
            slantValueTableLayoutPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            slantValueTableLayoutPanel.AutoSize = true;
            slantValueTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            slantValueTableLayoutPanel.ColumnCount = 2;
            slantValueTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            slantValueTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            slantValueTableLayoutPanel.Controls.Add(slantLabel, 0, 0);
            slantValueTableLayoutPanel.Controls.Add(slantResetButton, 1, 0);
            slantValueTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            slantValueTableLayoutPanel.Name = "slantValueTableLayoutPanel";
            slantValueTableLayoutPanel.RowCount = 1;
            slantValueTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            slantValueTableLayoutPanel.TabIndex = 9;
            //
            // slantTrackBar
            //
            slantTrackBar.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            mainTableLayoutPanel.SetColumnSpan(slantTrackBar, 2);
            slantTrackBar.Margin = new System.Windows.Forms.Padding(3);
            slantTrackBar.MouseWheelBarPartitions = 2000;
            slantTrackBar.Name = "slantTrackBar";
            slantTrackBar.Size = new System.Drawing.Size(60, 45);
            slantTrackBar.TabIndex = 10;
            slantTrackBar.TickFrequency = 1000;
            slantTrackBar.Value = 0;
            slantTrackBar.ValueChanged += slantTrackBar_Scroll;
            //
            // shiftCaptionLabel
            //
            shiftCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            shiftCaptionLabel.AutoSize = true;
            shiftCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            shiftCaptionLabel.Name = "shiftCaptionLabel";
            shiftCaptionLabel.TabIndex = 11;
            shiftCaptionLabel.Text = "Horizontal Shift";
            //
            // shiftLabel
            //
            shiftLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            shiftLabel.AutoSize = true;
            shiftLabel.Margin = new System.Windows.Forms.Padding(3);
            shiftLabel.Name = "shiftLabel";
            shiftLabel.TabIndex = 0;
            shiftLabel.Text = "0.0 %";
            shiftLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // shiftResetButton
            //
            shiftResetButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            shiftResetButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            shiftResetButton.FlatAppearance.BorderSize = 0;
            shiftResetButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            shiftResetButton.Margin = new System.Windows.Forms.Padding(3);
            shiftResetButton.Name = "shiftResetButton";
            shiftResetButton.Size = new System.Drawing.Size(30, 30);
            shiftResetButton.TabIndex = 1;
            shiftResetButton.Text = "";
            shiftResetButton.Click += shiftResetButton_Click;
            //
            // shiftValueTableLayoutPanel
            //
            shiftValueTableLayoutPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            shiftValueTableLayoutPanel.AutoSize = true;
            shiftValueTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            shiftValueTableLayoutPanel.ColumnCount = 2;
            shiftValueTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            shiftValueTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            shiftValueTableLayoutPanel.Controls.Add(shiftLabel, 0, 0);
            shiftValueTableLayoutPanel.Controls.Add(shiftResetButton, 1, 0);
            shiftValueTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            shiftValueTableLayoutPanel.Name = "shiftValueTableLayoutPanel";
            shiftValueTableLayoutPanel.RowCount = 1;
            shiftValueTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            shiftValueTableLayoutPanel.TabIndex = 12;
            //
            // shiftTrackBar
            //
            shiftTrackBar.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            mainTableLayoutPanel.SetColumnSpan(shiftTrackBar, 2);
            shiftTrackBar.Margin = new System.Windows.Forms.Padding(3);
            shiftTrackBar.MouseWheelBarPartitions = 200;
            shiftTrackBar.Name = "shiftTrackBar";
            shiftTrackBar.Size = new System.Drawing.Size(60, 45);
            shiftTrackBar.TabIndex = 13;
            shiftTrackBar.TickFrequency = 100;
            shiftTrackBar.Value = 0;
            shiftTrackBar.ValueChanged += shiftTrackBar_Scroll;
            //
            // folderButton
            //
            folderButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            folderButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            folderButton.FlatAppearance.BorderSize = 0;
            folderButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            folderButton.Margin = new System.Windows.Forms.Padding(3);
            folderButton.Name = "folderButton";
            folderButton.Size = new System.Drawing.Size(40, 40);
            folderButton.TabIndex = 14;
            folderButton.Text = "";
            folderButton.Click += folderButton_Click;
            //
            // folderLabel
            //
            folderLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            folderLabel.AutoEllipsis = true;
            mainTableLayoutPanel.SetColumnSpan(folderLabel, 2);
            folderLabel.Margin = new System.Windows.Forms.Padding(3);
            folderLabel.Name = "folderLabel";
            folderLabel.Size = new System.Drawing.Size(60, 20);
            folderLabel.TabIndex = 15;
            folderLabel.Text = "";
            folderLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // mainTableLayoutPanel
            //
            mainTableLayoutPanel.AutoSize = true;
            mainTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            mainTableLayoutPanel.ColumnCount = 2;
            mainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            mainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mainTableLayoutPanel.Controls.Add(enableCheckBox, 0, 0);
            mainTableLayoutPanel.Controls.Add(statusLabel, 1, 0);
            mainTableLayoutPanel.Controls.Add(actionsTableLayoutPanel, 0, 1);
            mainTableLayoutPanel.Controls.Add(lpmCaptionLabel, 0, 2);
            mainTableLayoutPanel.Controls.Add(lpmComboBox, 1, 2);
            mainTableLayoutPanel.Controls.Add(iocCaptionLabel, 0, 3);
            mainTableLayoutPanel.Controls.Add(iocComboBox, 1, 3);
            mainTableLayoutPanel.Controls.Add(autoSlantCheckBox, 0, 4);
            mainTableLayoutPanel.Controls.Add(slantCaptionLabel, 0, 5);
            mainTableLayoutPanel.Controls.Add(slantValueTableLayoutPanel, 1, 5);
            mainTableLayoutPanel.Controls.Add(slantTrackBar, 0, 6);
            mainTableLayoutPanel.Controls.Add(shiftCaptionLabel, 0, 7);
            mainTableLayoutPanel.Controls.Add(shiftValueTableLayoutPanel, 1, 7);
            mainTableLayoutPanel.Controls.Add(shiftTrackBar, 0, 8);
            mainTableLayoutPanel.Controls.Add(folderButton, 0, 9);
            mainTableLayoutPanel.Controls.Add(folderLabel, 0, 10);
            mainTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Top;
            mainTableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            mainTableLayoutPanel.Name = "mainTableLayoutPanel";
            mainTableLayoutPanel.RowCount = 11;
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.Size = new System.Drawing.Size(200, 380);
            mainTableLayoutPanel.TabIndex = 0;
            //
            // refreshTimer
            //
            refreshTimer.Interval = 500;
            refreshTimer.Tick += refreshTimer_Tick;
            //
            // ProcessorPanel
            //
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            Controls.Add(mainTableLayoutPanel);
            Name = "ProcessorPanel";
            Size = new System.Drawing.Size(200, 380);
            ((System.ComponentModel.ISupportInitialize)slantTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)shiftTrackBar).EndInit();
            actionsTableLayoutPanel.ResumeLayout(false);
            slantValueTableLayoutPanel.ResumeLayout(false);
            slantValueTableLayoutPanel.PerformLayout();
            shiftValueTableLayoutPanel.ResumeLayout(false);
            shiftValueTableLayoutPanel.PerformLayout();
            mainTableLayoutPanel.ResumeLayout(false);
            mainTableLayoutPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.CheckBox enableCheckBox;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.Button resetButton;
        private System.Windows.Forms.Button imageButton;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel actionsTableLayoutPanel;
        private System.Windows.Forms.Label lpmCaptionLabel;
        private SDRSharp.PanView.DoubleBufferedComboBox lpmComboBox;
        private System.Windows.Forms.Label iocCaptionLabel;
        private SDRSharp.PanView.DoubleBufferedComboBox iocComboBox;
        private System.Windows.Forms.CheckBox autoSlantCheckBox;
        private System.Windows.Forms.Label slantCaptionLabel;
        private System.Windows.Forms.Label slantLabel;
        private System.Windows.Forms.Button slantResetButton;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel slantValueTableLayoutPanel;
        private SDRSharp.PanView.DoubleBufferedTrackBar slantTrackBar;
        private System.Windows.Forms.Label shiftCaptionLabel;
        private System.Windows.Forms.Label shiftLabel;
        private System.Windows.Forms.Button shiftResetButton;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel shiftValueTableLayoutPanel;
        private SDRSharp.PanView.DoubleBufferedTrackBar shiftTrackBar;
        private System.Windows.Forms.Button folderButton;
        private System.Windows.Forms.Label folderLabel;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel mainTableLayoutPanel;
        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
