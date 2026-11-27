namespace SDRSharp.WEFAX
{
    partial class ImagePanel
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
            saveButton = new System.Windows.Forms.Button();
            stateLabel = new System.Windows.Forms.Label();
            iocLabel = new System.Windows.Forms.Label();
            lpmLabel = new System.Windows.Forms.Label();
            linesLabel = new System.Windows.Forms.Label();
            slantLabel = new System.Windows.Forms.Label();
            saveStatusLabel = new System.Windows.Forms.Label();
            readoutsFlowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            topTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            imageGraph = new SDRSharp.WEFAX.ImageGraph();
            mainTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            refreshTimer = new System.Windows.Forms.Timer(components);
            toolTip = new System.Windows.Forms.ToolTip(components);
            readoutsFlowLayoutPanel.SuspendLayout();
            topTableLayoutPanel.SuspendLayout();
            mainTableLayoutPanel.SuspendLayout();
            SuspendLayout();
            //
            // saveButton
            //
            saveButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            saveButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            saveButton.Margin = new System.Windows.Forms.Padding(3);
            saveButton.Name = "saveButton";
            saveButton.Size = new System.Drawing.Size(40, 40);
            saveButton.TabIndex = 0;
            saveButton.Text = "";
            saveButton.Click += saveButton_Click;
            //
            // stateLabel
            //
            stateLabel.AutoSize = true;
            stateLabel.Margin = new System.Windows.Forms.Padding(3);
            stateLabel.Name = "stateLabel";
            stateLabel.TabIndex = 0;
            stateLabel.Text = "State: Off";
            stateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // iocLabel
            //
            iocLabel.AutoSize = true;
            iocLabel.Margin = new System.Windows.Forms.Padding(3);
            iocLabel.Name = "iocLabel";
            iocLabel.TabIndex = 1;
            iocLabel.Text = "IOC: -";
            iocLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lpmLabel
            //
            lpmLabel.AutoSize = true;
            lpmLabel.Margin = new System.Windows.Forms.Padding(3);
            lpmLabel.Name = "lpmLabel";
            lpmLabel.TabIndex = 2;
            lpmLabel.Text = "LPM: -";
            lpmLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // linesLabel
            //
            linesLabel.AutoSize = true;
            linesLabel.Margin = new System.Windows.Forms.Padding(3);
            linesLabel.Name = "linesLabel";
            linesLabel.TabIndex = 3;
            linesLabel.Text = "Lines: 0";
            linesLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // slantLabel
            //
            slantLabel.AutoSize = true;
            slantLabel.Margin = new System.Windows.Forms.Padding(3);
            slantLabel.Name = "slantLabel";
            slantLabel.TabIndex = 4;
            slantLabel.Text = "Measured Slant: not measured";
            slantLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // saveStatusLabel
            //
            saveStatusLabel.AutoSize = true;
            saveStatusLabel.Margin = new System.Windows.Forms.Padding(3);
            saveStatusLabel.Name = "saveStatusLabel";
            saveStatusLabel.TabIndex = 5;
            saveStatusLabel.Text = "";
            saveStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // readoutsFlowLayoutPanel
            //
            readoutsFlowLayoutPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            readoutsFlowLayoutPanel.AutoSize = true;
            readoutsFlowLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            readoutsFlowLayoutPanel.Controls.Add(stateLabel);
            readoutsFlowLayoutPanel.Controls.Add(iocLabel);
            readoutsFlowLayoutPanel.Controls.Add(lpmLabel);
            readoutsFlowLayoutPanel.Controls.Add(linesLabel);
            readoutsFlowLayoutPanel.Controls.Add(slantLabel);
            readoutsFlowLayoutPanel.Controls.Add(saveStatusLabel);
            readoutsFlowLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            readoutsFlowLayoutPanel.Name = "readoutsFlowLayoutPanel";
            readoutsFlowLayoutPanel.TabIndex = 1;
            readoutsFlowLayoutPanel.WrapContents = true;
            //
            // topTableLayoutPanel
            //
            topTableLayoutPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            topTableLayoutPanel.AutoSize = true;
            topTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            topTableLayoutPanel.ColumnCount = 2;
            topTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            topTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            topTableLayoutPanel.Controls.Add(saveButton, 0, 0);
            topTableLayoutPanel.Controls.Add(readoutsFlowLayoutPanel, 1, 0);
            topTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            topTableLayoutPanel.Name = "topTableLayoutPanel";
            topTableLayoutPanel.RowCount = 1;
            topTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            topTableLayoutPanel.TabIndex = 0;
            //
            // imageGraph
            //
            imageGraph.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            imageGraph.Margin = new System.Windows.Forms.Padding(3);
            imageGraph.Name = "imageGraph";
            imageGraph.TabIndex = 1;
            //
            // mainTableLayoutPanel
            //
            mainTableLayoutPanel.ColumnCount = 1;
            mainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mainTableLayoutPanel.Controls.Add(topTableLayoutPanel, 0, 0);
            mainTableLayoutPanel.Controls.Add(imageGraph, 0, 1);
            mainTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            mainTableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            mainTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            mainTableLayoutPanel.Name = "mainTableLayoutPanel";
            mainTableLayoutPanel.RowCount = 2;
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mainTableLayoutPanel.Size = new System.Drawing.Size(500, 600);
            mainTableLayoutPanel.TabIndex = 0;
            //
            // refreshTimer
            //
            refreshTimer.Interval = 500;
            refreshTimer.Tick += refreshTimer_Tick;
            //
            // ImagePanel
            //
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            Controls.Add(mainTableLayoutPanel);
            Name = "ImagePanel";
            Size = new System.Drawing.Size(500, 600);
            readoutsFlowLayoutPanel.ResumeLayout(false);
            readoutsFlowLayoutPanel.PerformLayout();
            topTableLayoutPanel.ResumeLayout(false);
            topTableLayoutPanel.PerformLayout();
            mainTableLayoutPanel.ResumeLayout(false);
            mainTableLayoutPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Label stateLabel;
        private System.Windows.Forms.Label iocLabel;
        private System.Windows.Forms.Label lpmLabel;
        private System.Windows.Forms.Label linesLabel;
        private System.Windows.Forms.Label slantLabel;
        private System.Windows.Forms.Label saveStatusLabel;
        private System.Windows.Forms.FlowLayoutPanel readoutsFlowLayoutPanel;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel topTableLayoutPanel;
        private SDRSharp.WEFAX.ImageGraph imageGraph;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel mainTableLayoutPanel;
        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
