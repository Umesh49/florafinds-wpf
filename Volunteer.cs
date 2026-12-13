using FloraFinds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace FloraFinds
{
    public class Volunteer
    {
        public int VID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Pincode { get; set; }
        public string Landmark { get; set; }

        public List<string> Skills { get; set; }
        public int TravelDistance { get; set; }
        public String CertificationUpload { get; set; }


        public override string ToString()
        {
            return Name;
        }
    }

}
