using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkRequestTracker.Core.Dto;
using WorkRequestTracker.Core.Entities;
using WorkRequestTracker.Core.ServiceContracts;

namespace WorkRequestTracker.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class WorkRequestController : ControllerBase
    {
        private readonly IWorkRequestServices _workRequestService;
        public WorkRequestController(IWorkRequestServices workRequestService)
        {
            _workRequestService = workRequestService;
        }
        [HttpPost("AddWork")]
        public async Task<IActionResult> addWorkRequest(WorkCreateRequest wr)
        {
            if (wr == null)
            {
                return BadRequest("Invalid Request data");
            }
            WorkResponse workResponse = await _workRequestService.AddWork(wr);
            if (workResponse == null || workResponse.Success == false)
            {
                return BadRequest(workResponse);
            }
            return Ok(workResponse);
        }
        [HttpPost("GetWorks")]
        public async Task<IActionResult> getWorks()
        {
            List<WorkResponse> workResponse = await _workRequestService.GetWorks();
            if (workResponse==null || workResponse.Count()==0)
            {
                return BadRequest(workResponse);
            }
            return Ok(workResponse);
        }
    }
}
