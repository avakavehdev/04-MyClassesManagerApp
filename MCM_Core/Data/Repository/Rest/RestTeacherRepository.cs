using MCM_Core.Data.Model;
using MCM_Core.Data.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCM_Core.Data.Repository
{
    public class RestTeacherRepository : RestRepository<Teacher>, ITeacherRepository
    {
        public RestTeacherRepository(HttpClient httpClient)
            : base(httpClient, "https://yourapi.com/api/Teachers") { }

        public Task<IEnumerable<Teacher>> GetAllAsync(string searchText)
        {
            throw new NotImplementedException();
        }
    }
}
