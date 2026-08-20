using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjects.Common
{
    public class CreatePaymentRequest
    {
        public int Amount { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
