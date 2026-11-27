using SDRSharp.Common;
using SDRSharp.PanView;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SDRSharp.WEFAX
{
    // The image window: a floating window owned by the SDR# main window (above it, never docked), holding the
    // ImagePanel. Closing it hides it. The plugin creates it, themes it (docs\05-ui.md 5.6: a window the plugin creates
    // itself) and keeps its position and size in the settings.
    public class ImageForm : Form
    {
        private const int DefaultWidth = 600; // px, first opening
        private const int DefaultHeight = 700; // px
        private const int MinimumWidth = 200; // px
        private const int MinimumHeight = 200; // px

        private readonly ISharpControl _control;
        private readonly ImagePanel _imagePanel;
        private Rectangle _normalBounds;

        // bounds: the window's last position and size; empty for the first opening.
        public ImageForm(WEFAXProcessor processor, ISharpControl control, Rectangle bounds)
        {
            _control = control;
            _imagePanel = new ImagePanel(processor, control);
            _imagePanel.Dock = DockStyle.Fill;
            Controls.Add(_imagePanel);

            Text = "WEFAX Image";
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            MinimumSize = new Size(MinimumWidth, MinimumHeight);
            _normalBounds = bounds;

            _control.PropertyChanged += control_PropertyChanged;
        }

        // Position and size in the normal window state; empty until the window was shown.
        public Rectangle NormalBounds => _normalBounds;

        // Shows the window, or hides it when it is shown. anchor: a control of the plugin window, to find the SDR#
        // main window that owns this one.
        public void Toggle(Control anchor)
        {
            if (Visible)
            {
                Hide();
                return;
            }

            if (Owner == null)
            {
                var owner = anchor.FindForm();
                while (owner != null && owner.Owner != null)
                {
                    owner = owner.Owner;
                }
                Owner = owner;
            }
            if (_normalBounds.Width >= MinimumWidth && _normalBounds.Height >= MinimumHeight && IsOnScreen(_normalBounds))
            {
                Bounds = _normalBounds;
            }
            else
            {
                var area = Owner != null ? Owner.Bounds : Screen.PrimaryScreen.WorkingArea;
                Bounds = new Rectangle(area.Left + (area.Width - DefaultWidth) / 2, area.Top + (area.Height - DefaultHeight) / 2, DefaultWidth, DefaultHeight);
            }
            ApplyTheme();
            Show();
            StoreBounds();
        }

        public void StopRefresh()
        {
            _imagePanel.StopRefresh();
        }

        private static bool IsOnScreen(Rectangle bounds)
        {
            var screens = Screen.AllScreens;
            for (var i = 0; i < screens.Length; i++)
            {
                if (screens[i].WorkingArea.IntersectsWith(bounds))
                {
                    return true;
                }
            }
            return false;
        }

        private void ApplyTheme()
        {
            var dark = _control.ThemeIsDark;
            ThemeService.ApplyThemeToGui(this, dark, true);
            ThemeService.ApplyCommCtrlThemeToGui(this, dark, true);
            _imagePanel.ApplyTheme();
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

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
            base.OnFormClosing(e);
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);
            StoreBounds();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            StoreBounds();
        }

        private void StoreBounds()
        {
            if (Visible && WindowState == FormWindowState.Normal)
            {
                _normalBounds = Bounds;
            }
        }
    }
}
