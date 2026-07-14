using System;

namespace FileCopyApp
{
    internal class Reporter
    {
        private DateTime _lastUIUpdate = DateTime.MinValue;
        private long _previousTotalCopied = 0;
        private DateTime _lastTime = DateTime.Now;
        private double _lastSpeed = 0;

        public void MaybeReport(long totalCopied, long fileSize)
        {
            var now = DateTime.Now;
            bool isDone = totalCopied == fileSize;

            if ((now - _lastUIUpdate).TotalMilliseconds < 100 && !isDone)
                return;

            double interval = (now - _lastTime).TotalSeconds;
            if (interval > 0)
            {
                _lastSpeed = (totalCopied - _previousTotalCopied) / interval;
            }

            _previousTotalCopied = totalCopied;
            _lastTime = now;
            _lastUIUpdate = now;

            double fraction = (double)totalCopied / fileSize;
            long remainingBytes = fileSize - totalCopied;
            double remainingSeconds = _lastSpeed > 1
                ? remainingBytes / _lastSpeed
                : 0;

            Report(fraction, _lastSpeed, remainingSeconds);
        }

        public void Report(double fraction, double speed, double remainingSeconds)
        {
            const int width = 30;
            int filled = (int)(fraction * width);
            string bar = new string('#', filled) + new string('-', width - filled);

            string formatedSpeed = FormatSize(speed) + "/s";
            string remainingTime = TimeSpan.FromSeconds(remainingSeconds).ToString(@"hh\:mm\:ss");

            Console.Write($"\r[{bar}] {fraction * 100,5:0.0}%  {formatedSpeed,10}  ETA {remainingTime}   ");
        }

        private static string FormatSize(double bytes)
        {
            string[] units = { "B", "KB", "MB", "GB" };
            int unitIndex = 0;
            while (bytes >= 1024 && unitIndex < units.Length - 1)
            {
                bytes /= 1024;
                unitIndex++;
            }
            return $"{bytes:0.0} {units[unitIndex]}";
        }
    }
}