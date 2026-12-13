using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FloraFinds
{
    public class Feedback
    {
        public int FeedbackID { get; set; }
        public string ClientName { get; set; }
        public string VolunteerName { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public List<string> Photos { get; set; }
    }
}

