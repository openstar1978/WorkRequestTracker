using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkRequestTracker.Core.Entities
{
    public class WorkRequest
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string ClientName { get; set; }
        public string Description { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string Notes { get; set; }
    }
}
