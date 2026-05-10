using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkRequestTracker.Core.Dto;
using WorkRequestTracker.Core.Entities;

namespace WorkRequestTracker.Core.RepositoryContracts
{
    public interface IWorkRequestRepository
    {
        Task<WorkRequest> addRequest(WorkRequest wr);
        Task<string> updateRequestStatus(Guid id);
        Task<string> updateRequestNote(Guid id);
        Task<List<WorkRequest>> GetWorks();
    }
}
