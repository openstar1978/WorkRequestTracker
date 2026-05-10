using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkRequestTracker.Core.Dto;
using WorkRequestTracker.Core.Entities;

namespace WorkRequestTracker.Core.ServiceContracts
{
    public interface IWorkRequestServices
    {
        Task<WorkResponse> AddWork(WorkCreateRequest wr);
        Task<List<WorkResponse>> GetWorks();
    }
}
