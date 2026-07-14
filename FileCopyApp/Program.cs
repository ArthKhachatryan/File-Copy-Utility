using System;

namespace FileCopyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (!ArgsParser.TryParse(args, out var options, out string? error))
            {
                Console.WriteLine(error);
                return;
            }

            FileCopier.Copy(options.Source, options.Destination, options.BufferSize);
        }
    }
}