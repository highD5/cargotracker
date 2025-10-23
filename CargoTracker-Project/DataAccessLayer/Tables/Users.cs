using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Tables
{
    public class Users
    {
        public int UserId { get; set; }

        public String Name { get; set; }
        public String EmailId { get; set; }
        public int PhoneCode { get; set; }
        public String MobileNumber { get; set; }
        public String Password { get; set; }
        public int Active { get; set; }
        public int Arrival { get; set; }
        public int Allocation { get; set; }
        public int ManageMasters { get; set; }
        public int ManageUsers { get; set; }
        public int CargoArrivalPort { get; set; }
        public int CargoUnloadingPort { get; set; }

        public int ContainerStuffingPort { get; set; }

        public string Usertype { get; set; }

        
        public bool IsFirstlogin { get; set; }

       public string Reportingemails { get; set; }

        public string Username { get; set; }
    }
}
