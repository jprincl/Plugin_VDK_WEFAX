using SDRSharp.Common;
using SDRSharp.Radio;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SDRSharp.WEFAX
{
    public class WEFAXPlugin : ISharpPlugin, ICanLazyLoadGui, ISupportStatus, IExtendedNameProvider
    {
        private ISharpControl _control;
        private WEFAXProcessor _processor;
        private ImageForm _imageForm;
        private ProcessorPanel _configGui;

        public UserControl Gui
        {
            get
            {
                LoadGui();
                return _configGui;
            }
        }

        public bool IsActive => _processor.Enabled;

        public string DisplayName => "WEFAX Decoder";

        public string Category => SharpConstants.CategoryNameFFT;

        public string MenuItemName => "WEFAX Decoder";

        public void Initialize(ISharpControl control)
        {
            _control = control;

            _processor = new WEFAXProcessor();
            _processor.LPM = Utils.GetIntSetting("plugin.wefax.lpm", FaxDecoder.DefaultLPM);
            _processor.ManualIOC = Utils.GetIntSetting("plugin.wefax.ioc", FaxDecoder.IOC576);
            _processor.AutoSlant = Utils.GetBooleanSetting("plugin.wefax.autoSlant", true);
            _processor.ManualSlant = Utils.GetDoubleSetting("plugin.wefax.slant", WEFAXProcessor.DefaultSlant);
            _processor.Shift = Utils.GetDoubleSetting("plugin.wefax.shift", WEFAXProcessor.DefaultShift);
            _processor.SaveFolder = Utils.GetStringSetting("plugin.wefax.folder", Environment.GetFolderPath(Environment.SpecialFolder.MyPictures));
            _processor.DetectorType = _control.DetectorType;

            _control.RegisterStreamHook(_processor, ProcessorType.DecimatedAndFilteredIQ);
            _control.PropertyChanged += control_PropertyChanged;

            var imageBounds = new Rectangle(Utils.GetIntSetting("plugin.wefax.imageX", 0), Utils.GetIntSetting("plugin.wefax.imageY", 0), Utils.GetIntSetting("plugin.wefax.imageWidth", 0), Utils.GetIntSetting("plugin.wefax.imageHeight", 0));
            _imageForm = new ImageForm(_processor, _control, imageBounds);

            _processor.Enabled = Utils.GetBooleanSetting("plugin.wefax.enabled");
        }

        public void Close()
        {
            Utils.SaveSetting("plugin.wefax.enabled", _processor.Enabled);
            Utils.SaveSetting("plugin.wefax.lpm", _processor.LPM);
            Utils.SaveSetting("plugin.wefax.ioc", _processor.ManualIOC);
            Utils.SaveSetting("plugin.wefax.autoSlant", _processor.AutoSlant);
            Utils.SaveSetting("plugin.wefax.slant", _processor.ManualSlant);
            Utils.SaveSetting("plugin.wefax.shift", _processor.Shift);
            Utils.SaveSetting("plugin.wefax.folder", _processor.SaveFolder);
            var imageBounds = _imageForm.NormalBounds;
            Utils.SaveSetting("plugin.wefax.imageX", imageBounds.X);
            Utils.SaveSetting("plugin.wefax.imageY", imageBounds.Y);
            Utils.SaveSetting("plugin.wefax.imageWidth", imageBounds.Width);
            Utils.SaveSetting("plugin.wefax.imageHeight", imageBounds.Height);

            _processor.Enabled = false;
            _imageForm.StopRefresh();
            if (_configGui != null)
            {
                _configGui.StopRefresh();
            }

            _processor.Dispose();
        }

        public void LoadGui()
        {
            if (_configGui == null)
            {
                _configGui = new ProcessorPanel(_processor, _control, _imageForm);
            }
        }

        private void control_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "DetectorType":
                    _processor.DetectorType = _control.DetectorType;
                    break;
            }
        }
    }
}
