using SDRSharp.Radio;
using System;

namespace SDRSharp.WEFAX
{
    // The FM subcarrier of a USB channel to video: a complex band-pass around the subcarrier, then the instantaneous
    // frequency (phase step between two samples) mapped to 0 = black (1500 Hz), 1 = white (2300 Hz). Not clamped.
    public unsafe class SubcarrierDemodulator : IDisposable
    {
        public const double CenterFrequency = 1900.0; // Hz above the VFO frequency (USB)
        public const double BlackFrequency = 1500.0; // Hz
        public const double WhiteFrequency = 2300.0; // Hz
        private const double Bandwidth = 2600.0; // Hz, centred on CenterFrequency: 600 .. 3200 Hz
        private const int FilterOrder = 128;

        private ComplexFilter _filter;
        private Complex _previous;
        private float _scale;
        private float _offset;

        // sampleRate: S/s of the IQ given to Process.
        public void Configure(double sampleRate)
        {
            var kernel = FilterBuilder.MakeComplexKernel(sampleRate, FilterOrder, Bandwidth, CenterFrequency, WindowType.BlackmanHarris4);
            if (_filter != null)
            {
                _filter.Dispose();
            }
            _filter = new ComplexFilter(kernel);

            // frequency = phase step x rate / 2 pi; video = (frequency - black) / (white - black)
            _scale = (float)(sampleRate / (2.0 * Math.PI * (WhiteFrequency - BlackFrequency)));
            _offset = (float)(-BlackFrequency / (WhiteFrequency - BlackFrequency));
            _previous = new Complex(0.0f, 0.0f);
        }

        public void Reset()
        {
            _previous = new Complex(0.0f, 0.0f);
        }

        // iq: Complex, at least length elements, filtered in place. video: float, at least length elements.
        public void Process(UnsafeBuffer iq, UnsafeBuffer video, int length)
        {
            var iqPtr = (Complex*)iq;
            var videoPtr = (float*)video;
            _filter.Process(iqPtr, length);

            var previous = _previous;
            var scale = _scale;
            var offset = _offset;
            for (var i = 0; i < length; i++)
            {
                var sample = iqPtr[i];
                videoPtr[i] = (sample * ~previous).Argument() * scale + offset;
                previous = sample;
            }
            _previous = previous;
        }

        public void Dispose()
        {
            if (_filter != null)
            {
                _filter.Dispose();
                _filter = null;
            }
        }
    }
}
