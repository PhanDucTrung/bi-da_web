using TestWebAPI.Models;
using TestWebAPI.Repository.IBaseRepository;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Repository
{
    public interface IBanRepository : IBaseRepository<Ban>
    {
        public Task<IEnumerable<BanViewModel?>> GetAllIforban();
        public Task<Ban?> Gettbbyname(string? name);
    }
}
