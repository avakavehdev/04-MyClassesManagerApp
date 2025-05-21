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
    public class SQLClassRepository : SQLRepository<Class>, IClassRepository
    {
        MCM_DBContext _context;
        public SQLClassRepository(MCM_DBContext context) : base(context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Class>> GetAllClassesAsync() => await _context.Classes.Include(x => x.Teacher).ToListAsync();
    }
}
