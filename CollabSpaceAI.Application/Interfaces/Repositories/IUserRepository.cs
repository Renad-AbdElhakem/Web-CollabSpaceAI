using CollabSpaceAI.Domain.Entities.App;

namespace CollabSpaceAI.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<ApplicationUser?> GetByIdAsync(
            string userId,
            CancellationToken cancellationToken = default);
    }
}