using System;
using System.Collections.Generic;
using System.Text;

namespace CAMPUS.DOMAIN.Repositories
{
    public class RequestCounts
    {
        public int Open { get; set; }
        public int InProgress { get; set; }
        public int Resolved { get; set; }
        public int Urgent { get; set; }
    }
}
