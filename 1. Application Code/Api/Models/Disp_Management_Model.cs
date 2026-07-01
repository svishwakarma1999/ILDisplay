using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DisplayTrackingSystem.Models
{
    public class Disp_Management_Model
  {
        public int Id { get; set; }
        public string REGION { get; set; }
        public string BRANCH { get; set; }
        public string CHANNEL { get; set; }
        public string VIEWTYPE { get; set; }
        public string EOLTYPE { get; set; }        

    public string CUSTOMER { get; set; }
    public string PRODUCT { get; set; }
        public string SUBCATEGORY { get; set; }
    public string MODEL { get; set; }
  }

  public class SubDealerDisplayTrackingReportModel
  {
    public int Id { get; set; }
    public string BranchId { get; set; }
    public string Channel { get; set; }    
    public string Distributor { get; set; }
    public string Product { get; set; }

    public string StartDate { get; set; }
    public string EndDate { get; set; }    
  }

  public class RetailPolicyMasterModel
  {
    public int Id { get; set; }
    public string BranchId { get; set; }        
    public string Product { get; set; }

    public string Status { get; set; }
    public string StartDate { get; set; }
    public string EndDate { get; set; }
  }

    public class DisplayTrackingModel
    {     
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
    }

    public class UpdateDisplayTrackingModel
    {
        public string Id { get; set; }        
        public string DebitNoteNo { get; set; }
        public string DebitNoteDate { get; set; }
        public string Qty { get; set; }
        public string DebitAmount { get; set; }

        public string ManagementApprovalQty { get; set; }
        public string ManagementApprovalAprrovedTill { get; set; }
        public string ManagementApprovalepDate { get; set; }
        public string Reversaldetailno { get; set; }
        public string reversaldetaildate { get; set; }

        public string ReversalDetailQty { get; set; }
        public string ReversalDetailAmount { get; set; }
    }
}
