namespace CollabSpaceAI.Application.DTOs.Files
{
    public class ProjectFileDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Path { get; set; } = null!;
        public long Size { get; set; }
        public int ProjectId { get; set; }
        public string? UploadedById { get; set; }
        public string? UploadedByName { get; set; }
    }
}
