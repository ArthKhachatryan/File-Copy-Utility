namespace FileCopyApp
{
    internal static class ArgsParser
    {
        public static bool TryParse(string[] args, out CopyOptions options, out string? error)
        {
            string? source = null;
            string? destination = null;
            int bufferSize = 4096;
            options = default!;

            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "source":
                        if (i + 1 >= args.Length)
                        {
                            error = "Error: 'source' requires a value.";
                            return false;
                        }
                        source = args[++i];
                        break;

                    case "destination":
                        if (i + 1 >= args.Length)
                        {
                            error = "Error: 'destination' requires a value.";
                            return false;
                        }
                        destination = args[++i];
                        break;

                    case "bufferSize":
                        if (i + 1 >= args.Length || !int.TryParse(args[i + 1], out bufferSize))
                        {
                            error = "Error: 'bufferSize' requires a numeric value.";
                            return false;
                        }
                        i++;
                        break;

                    default:
                        error = $"Error: unknown argument '{args[i]}'.";
                        return false;
                }
            }

            if (source == null || destination == null)
            {
                error = "Usage: Program source <path> destination <path> [bufferSize <size>]";
                return false;
            }

            if (bufferSize <= 0)
            {
                error = "Error: bufferSize must be a positive number.";
                return false;
            }

            options = new CopyOptions(source, destination, bufferSize);
            error = null;
            return true;
        }
    }
}