using MCM_Core.Data.Model;
using MCM_Core.Data.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCM_Core.Data.Repository
{
    public class SQLSessionRepository : SQLRepository<Session>, ISessionRepository
    {
        MCM_DBContext _context;
        public SQLSessionRepository(MCM_DBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Session>> GetByClassDayIdAndDateAsync(Guid classDayId, DateTime date)
        {
            return await _context.Sessions.Where(x => x.ClassDayID == classDayId).Where(x => x.Date.Date == date.Date).ToListAsync();
        }

    }
}
