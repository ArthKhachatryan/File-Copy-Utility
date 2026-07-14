using System;
using System.IO;

namespace FileCopyApp
{
    internal static class FileCopier
    {
        public static void Copy(string source, string destination, int bufferSize)
        {
            long fileSize = new FileInfo(source).Length;

            using var sourceStream = new FileStream(source, FileMode.Open, FileAccess.Read);
            using var destinationStream = new FileStream(destination, FileMode.Create, FileAccess.Write);

            Console.WriteLine($"Copying: {source} -> {destination}");
            Console.WriteLine();

            var reporter = new Reporter();

            if (fileSize == 0)
            {
                reporter.Report(1.0, 0, 0);
                Console.WriteLine();
                return;
            }

            byte[] buffer = new byte[bufferSize];
            long totalCopied = 0;
            DateTime start = DateTime.Now;

            while (totalCopied < fileSize)
            {
                int chunkSize = (int)Math.Min(buffer.Length, fileSize - totalCopied);
                sourceStream.ReadExactly(buffer, 0, chunkSize);
                destinationStream.Write(buffer, 0, chunkSize);
                totalCopied += chunkSize;

                reporter.MaybeReport(totalCopied, fileSize);
            }

            reporter.Report(1.0, 0, 0);
            Console.WriteLine();
            Console.WriteLine($"Done in {(DateTime.Now - start):hh\\:mm\\:ss}");
        }
    }
}