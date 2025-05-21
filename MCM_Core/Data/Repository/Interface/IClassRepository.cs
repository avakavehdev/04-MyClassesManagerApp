using MCM_Core.Data.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCM_Core.Data.Repository
{
    public interface IClassRepository : IRepository<Class>
    {
        public Task<IEnumerable<Class>> GetAllClassesAsync();

    }
}
