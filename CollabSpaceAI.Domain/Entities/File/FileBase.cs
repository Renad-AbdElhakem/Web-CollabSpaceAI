namespace CollabSpaceAI.Domain.Entities.File
{
    public abstract class FileBase : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Path { get; set; } = null!;
        public long Size { get; set; }
        public string MimeType { get; set; } = null!;
    }
}
