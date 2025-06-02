using Microsoft.EntityFrameworkCore;
using TestWebAPI.Models;
using TestWebAPI.Repository.IBaseRepository;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Repository
{
    public interface ILoaiBanRepository: IBaseRepository<LoaiBan>
    {

        public Task<LoaiBan?> Getkindtbbyname(string? name);
      

    }
}
