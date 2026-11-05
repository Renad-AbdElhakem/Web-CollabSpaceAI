namespace CollabSpaceAI.Application.Interfaces.Repositories
{
    public interface IProjectRepository
    {
        Task<bool> ExistsAsync(int projectId);
    }
}