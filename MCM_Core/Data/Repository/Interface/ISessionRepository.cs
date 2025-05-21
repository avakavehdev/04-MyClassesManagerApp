using MCM_Core.Data.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCM_Core.Data.Repository.Interface
{
    public interface ISessionRepository : IRepository<Session>
    {
        Task<List<Session>> GetByClassDayIdAndDateAsync(Guid classDayId, DateTime date);
    }
}
