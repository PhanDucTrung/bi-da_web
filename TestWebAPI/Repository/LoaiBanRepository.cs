using Microsoft.EntityFrameworkCore;
using TestWebAPI.Models;
using TestWebAPI.Repository.IBaseRepository;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Repository
{
    public class LoaiBanRepository : BaseRepository<LoaiBan>, ILoaiBanRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        public LoaiBanRepository(ApplicationDbContext context, IConfiguration config) : base(context)
        {
            _context = context;
            _config = config;
        }

        public async Task<LoaiBan?> Getkindtbbyname(string? name)
        {       
            return await _context.LoaiBan.FirstOrDefaultAsync(a => a.TenLoaiBan == name);
        }
    }
}
