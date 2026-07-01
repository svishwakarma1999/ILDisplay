using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DisplayTrackingSystem.Models
{
    public class DisplayPolicyModel
    {
public string POLICY_ID { get; set; }
        public string CHANNEL { get; set; }
        public string BRANCH { get; set; }
        public string BRANCH_TYPE { get; set; }
        public string PRODUCT { get; set; }
        public string GRADE { get; set; }
        public string MODEL { get; set; }
        public string DISPLAY_DISCOUNT { get; set; }
        public string DP_VALUE1 { get; set; }
        public string DISPLAY_DISCOUNT1 { get; set; }
        public string DP_VALUE2 { get; set; }
        public string DISPLAY_DISCOUNT2 { get; set; }
        public string DP_VALUE3 { get; set; }
        public string DISPLAY_DISCOUNT3 { get; set; }

        public string BILL_TO_CODE { get; set; }

        public string Effective_From_Date { get; set; }

        public string Effective_To_Date { get; set; }

    public string Create_By { get; set; }

  }
}
