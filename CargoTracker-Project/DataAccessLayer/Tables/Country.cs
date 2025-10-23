using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Tables
{
    public class Country
    {
        public int CountryId { get; set; }

        public String ShortName { get; set; }

        public String Name { get; set; }

        public int PhoneCode { get; set; }

        public String GMT { get; set; }
    }
}
