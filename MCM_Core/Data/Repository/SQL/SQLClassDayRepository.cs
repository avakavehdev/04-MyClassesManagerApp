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
    public class SQLClassDayRepository : SQLRepository<ClassDay>, IClassDayRepository
    {
        MCM_DBContext _context;
        public SQLClassDayRepository(MCM_DBContext context) : base(context)
        {
            _context = context;
        }
        public async Task<IEnumerable<ClassDay>> GetByClassIDAsync(Guid classID)
        {
            return await _context.ClassDays.Where(x => x.ClassID == classID).ToListAsync();
        }

        public async Task<IEnumerable<ClassDay>> GetByDayOfWeekAsync(DayOfWeek dayOfWeek)
        {
            return await _context.ClassDays.Include(x => x.Class).Where(x => x.DayOfWeek == dayOfWeek).ToListAsync();
        }
    }
}

