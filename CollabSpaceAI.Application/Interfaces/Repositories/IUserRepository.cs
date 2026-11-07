using CollabSpaceAI.Domain.Entities.App;

namespace CollabSpaceAI.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<ApplicationUser?> GetByIdAsync(string userId);
        Task<List<ApplicationUser>> GetUsersByIdsAsync(List<string> userIds);


    }
}