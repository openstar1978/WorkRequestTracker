using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkRequestTracker.Core.Entities;
using WorkRequestTracker.Core.RepositoryContracts;
using WorkRequestTracker.Infrastructure.Context;

namespace WorkRequestTracker.Infrastructure.Repositories
{
    public class WorkRequestRepositories : IWorkRequestRepository
    {
        private readonly ApplicationDbContext _context;
        public WorkRequestRepositories(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<WorkRequest> addRequest(WorkRequest wr)
        {
            wr.Id = Guid.NewGuid();
            _context.Add(wr);
            await _context.SaveChangesAsync();
            return wr;
            //throw new NotImplementedException();
        }
        public async Task<List<WorkRequest>> GetWorks()
        {

            return await _context.WorkRequests.ToListAsync();
            //throw new NotImplementedException();
        }

        public Task<string> updateRequestNote(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<string> updateRequestStatus(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
