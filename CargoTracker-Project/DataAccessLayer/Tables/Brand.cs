using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Tables
{
    public  class Brand
    {
        public int BrandId { get; set; }

        public int VarietyId { get; set; }

        public String BrandName { get; set; }

        public String Description { get; set; }

        public int Active { get; set; }


    }
}
