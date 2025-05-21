using MCM_Core.Data.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCM_Core.Data.Repository.Interface
{
    public interface IClassDayRepository : IRepository<ClassDay>
    {
        public Task<IEnumerable<ClassDay>> GetByClassIDAsync(Guid classId);
        public Task<IEnumerable<ClassDay>> GetByDayOfWeekAsync(DayOfWeek dayOfWeek);
    }
}
