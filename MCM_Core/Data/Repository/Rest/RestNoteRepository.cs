using MCM_Core.Data.Model;
using MCM_Core.Data.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCM_Core.Data.Repository
{
    public class RestNoteRepository : RestRepository<Note>, INoteRepository
    {
        public RestNoteRepository(HttpClient httpClient)
            : base(httpClient, "https://yourapi.com/api/Teachers") { }


    }
}
