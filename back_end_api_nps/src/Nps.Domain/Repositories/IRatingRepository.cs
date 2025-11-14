using Nps.Domain.Entities;

namespace Nps.Domain.Repositories
{
    public interface IRatingRepository
    {
        Task AddAsync(Rating rating);
        Task<bool> HasUserVotedAsync(int userId);
        Task<double> CalculateNpsAsync();
    }
}
