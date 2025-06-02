using TestWebAPI.Models;
using TestWebAPI.Repository.IBaseRepository;

namespace TestWebAPI.Repository
{
    public class QuyenRepository : BaseRepository<Quyen>, IQuyenRepository
    {
        public QuyenRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
