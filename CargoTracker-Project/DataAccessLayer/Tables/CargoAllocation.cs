using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Tables
{
    public class CargoAllocation
    {
        public int allocationid { get; set; }

        public int shipperid { get; set; }

        public int brandid { get; set; }

        public float AvailbleQty { get; set; }

        public int orderid { get; set; }

        public int BLNO { get; set; }

        public String POD { get; set; }

        public int ReqQty { get; set; }

        public float AllocateQty { get; set; }

        public float BalanceQty { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public int ModifiedBy { get; set; }

        public DateTime ModifiedDate { get; set; }

    }
}
