using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Tables
{
    public class varieties
    {
        public int VarietyId { get; set; }

        public string VarietyName { get; set; }

        public string Description { get; set; }

        public int Active { get; set; }

        public int Createdby { get; set; }

        public DateTime CreateDate { get; set; }

        public int ModifiedBy { get; set; }

        public DateTime ModifiedDate { get; set; }

        public int User_id { get; set; }
    }
}
