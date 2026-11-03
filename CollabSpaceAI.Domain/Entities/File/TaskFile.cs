namespace CollabSpaceAI.Domain.Entities.File
{
    public class TaskFile : FileBase
    {
        public Guid TaskId { get; set; }
        public TaskItem Task { get; set; } = null!;
    }
}
