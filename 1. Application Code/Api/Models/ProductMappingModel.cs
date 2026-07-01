using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DisplayTrackingSystem.Models
{
    public class ProductMappingModel
    {
        public int Id { get; set; }
        
        public string BILL_TO_CODE { get; set; }
        public string BILL_TO_Name { get; set; }
        
        public string Channel_Name { get; set; }
        public string Branch { get; set; }
        public string AMName { get; set; }
        public string Product { get; set; }
        public string Apply_Date { get; set; }        
        public string EndDate { get; set; }

    public string Create_By { get; set; }
  }
}
