namespace CollabSpaceAI.Application.Interfaces
{
    public interface IProjectRepository
    {
        Task<bool> ExistsAsync(int projectId);
    }
}