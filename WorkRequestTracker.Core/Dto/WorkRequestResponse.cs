using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkRequestTracker.Core.Dto
{
    public record WorkResponse(Guid Id, string Title, string ClientName, string Description,string Priority,string Status,DateTime? DueDate,DateTime CreateDate,DateTime? UpdateDate, string Notes, bool Success);
}
