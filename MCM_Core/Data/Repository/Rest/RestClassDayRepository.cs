using MCM_Core.Data.Model;
using MCM_Core.Data.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCM_Core.Data.Repository
{
    public class RestClassDayRepository : RestRepository<ClassDay>, IClassDayRepository
    {
        public RestClassDayRepository(HttpClient client)
            : base(client, "https://yourapi.com/api/classdays") { }

        public Task<IEnumerable<ClassDay>> GetByClassIDAsync(Guid classId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ClassDay>> GetByDayOfWeekAsync(DayOfWeek dayOfWeek)
        {
            throw new NotImplementedException();
        }
    }
}
