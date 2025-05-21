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
    public class SQLNoteRepository : SQLRepository<Note>, INoteRepository
    {
        MCM_DBContext _context;
        public SQLNoteRepository(MCM_DBContext context) : base(context)
        {
            _context = context;
        }
    }
}
