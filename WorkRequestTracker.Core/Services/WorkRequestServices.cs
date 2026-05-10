using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkRequestTracker.Core.Dto;
using WorkRequestTracker.Core.Entities;
using WorkRequestTracker.Core.RepositoryContracts;
using WorkRequestTracker.Core.ServiceContracts;

namespace WorkRequestTracker.Core.Services
{
    public class WorkRequestServices : IWorkRequestServices
    {
        private readonly IWorkRequestRepository _workRequestRepository;
        public WorkRequestServices(IWorkRequestRepository workRequestRepository)
        {
            _workRequestRepository = workRequestRepository;
        }
        public async Task<WorkResponse> AddWork(WorkCreateRequest workRequest)
        {
            WorkRequest wr = new WorkRequest()
            {
                ClientName = workRequest.ClientName,
                Description=workRequest.Description,
                Notes=workRequest.Notes,
                Priority=workRequest.Priority.ToString(),
                Status=workRequest.Status.ToString(),
                Title=workRequest.Title,
                DueDate=workRequest.DueDate,
                CreateDate=DateTime.Now,
               
            };
            WorkRequest workRequests = await _workRequestRepository.addRequest(wr);
            if (workRequests == null)
            {
                return null;
            }
            return new WorkResponse(workRequests.Id,workRequests.Title,workRequests.ClientName, workRequests.Description,workRequests.Priority,workRequests.Status,workRequests.DueDate,workRequests.CreateDate,workRequests.UpdateDate,workRequests.Notes ,Success: true);
        }

        public async Task<List<WorkResponse>> GetWorks()
        {
           var works = await _workRequestRepository.GetWorks();
            if (works.Count()<=0)
            {
                return null;
            }
            List<WorkResponse> wr = new List<WorkResponse>();
            foreach(var ab in works)
            {
                wr.Add(new WorkResponse(
                   ab.Id,
                    ab.Title,
                    ab.ClientName,
                    ab.Description,
                    ab.Priority.ToString(),
                    ab.Status.ToString(),
                    ab.DueDate,
                    ab.CreateDate,
                    ab.UpdateDate,
                    ab.Notes,
                    true
                ));
            }
            return wr;
        }
    }
}
