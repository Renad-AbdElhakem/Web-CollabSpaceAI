namespace CollabSpaceAI.Domain.Entities.File
{
    public abstract class FileBase
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Path { get; set; } = null!;
        public long Size { get; set; }
    }
}
