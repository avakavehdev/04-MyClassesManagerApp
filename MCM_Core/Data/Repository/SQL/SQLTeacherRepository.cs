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
    public class SQLTeacherRepository : SQLRepository<Teacher>, ITeacherRepository
    {
        MCM_DBContext _context;
        public SQLTeacherRepository(MCM_DBContext context) : base(context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Teacher>> GetAllAsync(string searchText)
        {
            return await _context.Teacher.Where(r => r.Name.ToLower().Contains(searchText.ToLower())).ToListAsync();
        }
    }
}