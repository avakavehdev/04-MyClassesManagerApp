using MCM_Core.Data.Model;
using MCM_Core.Data.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCM_Core.Data.Repository
{
    public class RestSessionRepository : RestRepository<Session>, ISessionRepository
    {
        public RestSessionRepository(HttpClient httpClient)
            : base(httpClient, "https://yourapi.com/api/sessions") { }

        public Task<List<Session>> GetByClassDayIdAndDateAsync(Guid classDayId, DateTime date)
        {
            throw new NotImplementedException();
        }
    }
}
