using SDRSharp.Common;
using SDRSharp.PanView;
using SDRSharp.Radio;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SDRSharp.WEFAX
{
    public partial class ProcessorPanel : UserControl
    {
        private const int SlantSteps = 10; // track bar units per ppm
        private const int ShiftSteps = 10; // track bar units per %
        private const int FolderTextLength = 30; // characters shown of the folder path

        private WEFAXProcessor _processor;
        private ISharpControl _control;
        private ImageForm _imageForm;
        private Bitmap _startIcon;
        private Bitmap _startDarkIcon;
        private Bitmap _stopIcon;
        private Bitmap _stopDarkIcon;
        private Bitmap _resetIcon;
        private Bitmap _resetDarkIcon;
        private Bitmap _folderIcon;
        private Bitmap _folderDarkIcon;
        private Bitmap _imageIcon;
        private Bitmap _imageDarkIcon;

        public ProcessorPanel(WEFAXProcessor processor, ISharpControl control, ImageForm imageForm)
        {
            _processor = processor;
            _control = control;
            _imageForm = imageForm;

            InitializeComponent();

            this.AutoSize = true;
            this.Dock = DockStyle.Top;

            for (var i = 0; i < WEFAXProcessor.LPMValues.Length; i++)
            {
                lpmComboBox.Items.Add(WEFAXProcessor.LPMValues[i].ToString());
            }
            for (var i = 0; i < WEFAXProcessor.IOCValues.Length; i++)
            {
                iocComboBox.Items.Add(WEFAXProcessor.IOCValues[i].ToString());
            }
            slantTrackBar.Maximum = (int)(WEFAXProcessor.MaxSlant * SlantSteps);
            slantTrackBar.Minimum = -(int)(WEFAXProcessor.MaxSlant * SlantSteps);
            shiftTrackBar.Maximum = (int)(WEFAXProcessor.MaxShift * ShiftSteps);
            shiftTrackBar.Minimum = -(int)(WEFAXProcessor.MaxShift * ShiftSteps);

            _startIcon = IconLoader.Load("start.png");
            _startDarkIcon = IconLoader.Load("start_dark.png");
            _stopIcon = IconLoader.Load("stop.png");
            _stopDarkIcon = IconLoader.Load("stop_dark.png");
            _resetIcon = IconLoader.Load("reset.png");
            _resetDarkIcon = IconLoader.Load("reset_dark.png");
            _folderIcon = IconLoader.Load("folder.png");
            _folderDarkIcon = IconLoader.Load("folder_dark.png");
            _imageIcon = IconLoader.Load("image.png");
            _imageDarkIcon = IconLoader.Load("image_dark.png");
            toolTip.SetToolTip(startButton, "Start a reception now (phasing, then image)");
            toolTip.SetToolTip(stopButton, "Stop the reception; the image is kept");
            toolTip.SetToolTip(resetButton, "Stop and clear the image");
            toolTip.SetToolTip(folderButton, "Choose the folder of the PNG files");
            toolTip.SetToolTip(imageButton, "Show / hide the image window");
            toolTip.SetToolTip(autoSlantCheckBox, "Add the slant measured on the phasing lines to the manual slant");
            toolTip.SetToolTip(iocCaptionLabel, "IOC of a manual start; an automatic start takes it from the start tone");
            toolTip.SetToolTip(slantResetButton, "Set the manual slant to " + WEFAXProcessor.DefaultSlant.ToString("0.0") + " ppm");
            toolTip.SetToolTip(shiftResetButton, "Set the horizontal shift to " + WEFAXProcessor.DefaultShift.ToString("0.0") + " %");

            enableCheckBox.Checked = _processor.Enabled;
            lpmComboBox.SelectedIndex = Math.Max(Array.IndexOf(WEFAXProcessor.LPMValues, _processor.LPM), 0);
            iocComboBox.SelectedIndex = Math.Max(Array.IndexOf(WEFAXProcessor.IOCValues, _processor.ManualIOC), 0);
            autoSlantCheckBox.Checked = _processor.AutoSlant;
            slantTrackBar.Value = Math.Min(Math.Max((int)Math.Round(_processor.ManualSlant * SlantSteps), slantTrackBar.Minimum), slantTrackBar.Maximum);
            shiftTrackBar.Value = Math.Min(Math.Max((int)Math.Round(_processor.Shift * ShiftSteps), shiftTrackBar.Minimum), shiftTrackBar.Maximum);

            enableCheckBox_ValueChanged(null, null);
            lpmComboBox_SelectedIndexChanged(null, null);
            iocComboBox_SelectedIndexChanged(null, null);
            autoSlantCheckBox_CheckedChanged(null, null);
            slantTrackBar_Scroll(null, null);
            shiftTrackBar_Scroll(null, null);
            ShowFolder();

            _control.PropertyChanged += control_PropertyChanged;
            ApplyTheme();
        }

        public void StopRefresh()
        {
            refreshTimer.Enabled = false;
        }

        private void ApplyTheme()
        {
            var dark = _control.ThemeIsDark;
            startButton.BackgroundImage = dark ? _startDarkIcon : _startIcon;
            stopButton.BackgroundImage = dark ? _stopDarkIcon : _stopIcon;
            resetButton.BackgroundImage = dark ? _resetDarkIcon : _resetIcon;
            slantResetButton.BackgroundImage = dark ? _resetDarkIcon : _resetIcon;
            shiftResetButton.BackgroundImage = dark ? _resetDarkIcon : _resetIcon;
            folderButton.BackgroundImage = dark ? _folderDarkIcon : _folderIcon;
            imageButton.BackgroundImage = dark ? _imageDarkIcon : _imageIcon;
        }

        private void ShowFolder()
        {
            var folder = _processor.SaveFolder;
            folderLabel.Text = folder.EllipsisString(FolderTextLength);
            toolTip.SetToolTip(folderLabel, folder);
        }

        private void control_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "ThemeIsDark":
                    ApplyTheme();
                    break;
            }
        }

        private void enableCheckBox_ValueChanged(object sender, EventArgs e)
        {
            _processor.Enabled = enableCheckBox.Checked;
            startButton.Enabled = enableCheckBox.Checked;
            stopButton.Enabled = enableCheckBox.Checked;
            resetButton.Enabled = enableCheckBox.Checked;
            refreshTimer.Enabled = enableCheckBox.Checked;
            refreshTimer_Tick(null, null);
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            _processor.StartReception();
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            _processor.StopReception();
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            _processor.ResetImage();
        }

        private void lpmComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            var index = lpmComboBox.SelectedIndex;
            if (index >= 0)
            {
                _processor.LPM = WEFAXProcessor.LPMValues[index];
            }
        }

        private void iocComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            var index = iocComboBox.SelectedIndex;
            if (index >= 0)
            {
                _processor.ManualIOC = WEFAXProcessor.IOCValues[index];
            }
        }

        private void autoSlantCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _processor.AutoSlant = autoSlantCheckBox.Checked;
        }

        private void slantTrackBar_Scroll(object sender, EventArgs e)
        {
            _processor.ManualSlant = (double)slantTrackBar.Value / SlantSteps;
            slantLabel.Text = _processor.ManualSlant.ToString("+0.0;-0.0;0.0") + " ppm";
        }

        private void shiftTrackBar_Scroll(object sender, EventArgs e)
        {
            _processor.Shift = (double)shiftTrackBar.Value / ShiftSteps;
            shiftLabel.Text = _processor.Shift.ToString("+0.0;-0.0;0.0") + " %";
        }

        private void slantResetButton_Click(object sender, EventArgs e)
        {
            slantTrackBar.Value = (int)Math.Round(WEFAXProcessor.DefaultSlant * SlantSteps);
        }

        private void shiftResetButton_Click(object sender, EventArgs e)
        {
            shiftTrackBar.Value = (int)Math.Round(WEFAXProcessor.DefaultShift * ShiftSteps);
        }

        private void folderButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.SelectedPath = _processor.SaveFolder;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _processor.SaveFolder = dialog.SelectedPath;
                    ShowFolder();
                }
            }
        }

        private void imageButton_Click(object sender, EventArgs e)
        {
            _imageForm.Toggle(this);
        }

        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            statusLabel.Text = StatusText.Get(_processor);
        }
    }
}
