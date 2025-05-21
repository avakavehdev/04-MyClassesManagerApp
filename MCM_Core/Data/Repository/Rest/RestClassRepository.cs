using MCM_Core.Data.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCM_Core.Data.Repository
{
    public class RestClassRepository : RestRepository<Class>, IClassRepository
    {
        public RestClassRepository(HttpClient httpClient)
            : base(httpClient, "https://yourapi.com/api/classes") { }

        public Task<IEnumerable<Class>> GetAllClassesAsync()
        {
            throw new NotImplementedException();
        }
    }
}
