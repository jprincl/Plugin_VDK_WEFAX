using SDRSharp.Radio;
using System;

namespace SDRSharp.WEFAX
{
    // The status both panels show: the first stage that stops the decoder, else its state. UI thread.
    public static class StatusText
    {
        private const int NoInputTimeout = 1000; // ms without a buffer from the host

        public static string Get(WEFAXProcessor processor)
        {
            if (!processor.Enabled)
            {
                var failure = processor.Failure;
                return failure != null ? "Failed: " + failure : "Off";
            }
            if (Environment.TickCount64 - processor.LastInputTime > NoInputTimeout)
            {
                return "No input";
            }
            if (processor.RateTooLow)
            {
                return "Rate below " + WEFAXProcessor.MinSampleRate.ToString("0") + " S/s";
            }
            if (processor.DetectorType != DetectorType.USB)
            {
                return "Select USB";
            }

            var text = processor.State.ToString();
            var gaps = processor.GapCount;
            if (gaps > 0)
            {
                text += ", gaps: " + gaps;
            }
            return text;
        }
    }
}
