using SDRSharp.Common;
using SDRSharp.PanView;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SDRSharp.WEFAX
{
    // The content of the image window (ImageForm): the reception read-outs, the live image and the PNG save.
    public partial class ImagePanel : UserControl
    {
        private WEFAXProcessor _processor;
        private ISharpControl _control;
        private Bitmap _saveIcon;
        private Bitmap _saveDarkIcon;
        private int _shownLines = -1;
        private int _shownVersion = -1;
        private int _shownWidth = -1;

        public ImagePanel(WEFAXProcessor processor, ISharpControl control)
        {
            _processor = processor;
            _control = control;

            InitializeComponent();

            _saveIcon = IconLoader.Load("save.png");
            _saveDarkIcon = IconLoader.Load("save_dark.png");
            toolTip.SetToolTip(saveButton, "Save the image as PNG to the plugin's folder");

            imageGraph.SetImage(_processor.Image);
            ApplyTheme();
        }

        public void StopRefresh()
        {
            refreshTimer.Enabled = false;
        }

        // UI thread, by the window after it themed itself (creation and "ThemeIsDark").
        public void ApplyTheme()
        {
            saveButton.BackgroundImage = _control.ThemeIsDark ? _saveDarkIcon : _saveIcon;
            imageGraph.SetColors(ThemeService.GetDisplayedBackColor(imageGraph, _control.ThemeBackColor));
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            refreshTimer.Enabled = Visible;
            if (Visible)
            {
                refreshTimer_Tick(null, null);
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            _processor.SaveImage();
            ShowSaveStatus();
        }

        private void ShowSaveStatus()
        {
            var saveStatus = _processor.SaveStatus;
            saveStatusLabel.Text = saveStatus != null ? saveStatus : "";
        }

        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            stateLabel.Text = "State: " + StatusText.Get(_processor);
            if (!_processor.Enabled)
            {
                return;
            }

            var image = _processor.Image;
            var lines = image.LineCount;
            var version = image.Version;
            var width = image.Width;
            var measuredSlant = _processor.MeasuredSlant;

            iocLabel.Text = "IOC: " + _processor.IOC;
            lpmLabel.Text = "LPM: " + _processor.SessionLPM;
            linesLabel.Text = "Lines: " + lines;
            slantLabel.Text = "Measured Slant: " + (double.IsNaN(measuredSlant) ? "not measured" : measuredSlant.ToString("+0.0;-0.0;0.0") + " ppm");
            ShowSaveStatus();

            if (lines != _shownLines || version != _shownVersion || width != _shownWidth)
            {
                _shownLines = lines;
                _shownVersion = version;
                _shownWidth = width;
                imageGraph.UpdateImage();
            }
        }
    }
}
