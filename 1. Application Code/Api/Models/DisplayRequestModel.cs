using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DisplayTrackingSystem.Models
{
    public class DisplayRequestModel
    {
        public int Id { get; set; }

        public string HEADER_CODE { get; set; }
        public string BILL_TO_CODE { get; set; }
        public string GTM_CODE { get; set; }
        public int Product_Id { get; set; }
        public int Size_Capacity { get; set; }
        public string ActualQuantity { get; set; }
        public string IssuedQuantity { get; set; }
        public string BalanceQuantity { get; set; }
        public string Model { get; set; }
    public string Branch_Id { get; set; }
    public string Create_By { get; set; }
        public string BAM_ID { get; set; }
        public string BM_ID { get; set; }
        public string RBH_ID { get; set; }
        public string APPROVED_NOT_BILLED_QTY { get; set; }

        public int DisplayBillingUnit { get; set; }
        public int DisplayBill { get; set; }

        public int IsDisplayUnit { get; set; }

    }

  public class UpdateDisplayApprovalModel
  {
    public int RequestId { get; set; }
    public string Role { get; set; }
    public string Status { get; set; }

    public string REMARKS { get; set; }
  }

  public class EolApprovalModel
  {
    public int REQUEST_ID { get; set; }

    public string EOL_DATE { get; set; }
    public string EOL_TRIGGER_DATE { get; set; }
    public string REMARKS { get; set; }    
    public string Create_By { get; set; }
  }

  public class DisplayManageDebitNoteModel
  {
    public string Branch { get; set; }
    public string Bill_TO_Code { get; set; }
    public string Product { get; set; }
    public int Product_Id { get; set; }
    public string Model { get; set; }
        public string GTMCode { get; set; }
        public string Create_By { get; set; }
  }

  public class SellInDataModel
  {
    public string SellInDate { get; set; }
    public string SellInStatus { get; set; }        
  }

}
