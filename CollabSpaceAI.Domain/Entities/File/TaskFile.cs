namespace CollabSpaceAI.Domain.Entities.File
{
    public class TaskFile : FileBase
    {
        public int TaskId { get; set; }
        public TaskItem Task { get; set; } = null!;
    }
}
