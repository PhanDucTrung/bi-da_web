using TestWebAPI.Models;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Services
{
    public interface IBanService
    {
        public Task<IEnumerable<BanViewModel?>> GetAllIforban();
        public Task<Ban?> addBan(BanViewModel ban);
        public Task<Ban?> UpdateBan(BanViewModel ban);

        public Task<IEnumerable<LoaiBan?>> addLoaiBan(BanViewModel banViewModel);

        public Task<IEnumerable<LoaiBan?>> UpdateLoaiBan(BanViewModel banViewModel);
        public Task<IEnumerable<LoaiBan?>> GetAllLoaiBan();
    }
}
