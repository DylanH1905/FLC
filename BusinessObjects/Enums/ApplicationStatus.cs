using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjects.Enums
{
    public enum ApplicationStatus
    {
        PENDING = 1,
        ACCEPTED = 2,
        REJECTED = 3,
        CANCELLED = 4,
        IN_PROGRESS = 5,
        COMPLETED = 6,
        WAITING_FOR_REVIEW = 7,
    }
}
