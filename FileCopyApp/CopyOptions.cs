namespace FileCopyApp
{
    internal class CopyOptions
    {
        public string Source { get; set; }
        public string Destination { get; set; }
        public int BufferSize { get; set; }

        public CopyOptions(string source, string destination, int bufferSize)
        {
            Source = source;
            Destination = destination;
            BufferSize = bufferSize;
        }
    }
}