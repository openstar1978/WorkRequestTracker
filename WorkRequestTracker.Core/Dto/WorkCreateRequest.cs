using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkRequestTracker.Core.Dto
{
    public class WorkCreateRequest
    {
        public string Title { get; set; }
        public string ClientName { get; set; }
        public string Description { get; set; }
        public PriorityOption Priority { get; set; }
        public StatusOption Status { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string Notes { get; set; }
    }
}
