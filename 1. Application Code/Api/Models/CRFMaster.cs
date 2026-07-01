using System;
using System.Collections.Generic;

namespace DisplayTrackingSystem.Models
{

    public class CRFDetails
    {
        public CRFMaster CRF_MASTER { get; set; }
        public List<PARTNER_DETAILS> PARTNER_DETAILS { get; set; }
        public List<CFR_ADDRESS> CFR_ADDRESS { get; set; }

        public System.Data.DataTable PROD_VALUE { get; set; }

        public System.Data.DataTable ANNUAL_PROP_BUSS { get; set; }
        public List<CRFDocMaster> FILE_DOCS_PATH { get; set; }
    }
    
    public class KeyNameValues
    {
        public string KeyName { get; set; }
        public string KeyValue { get; set; }
    }

    public class MailAttachments
    {
        public byte[] FileBytes { get; set; }
        public string FileName { get; set; }
        public string FileExtenstion { get; set; }
    }
    public class CRFBase
    {
        public int USER_ID { get; set; }
        public string USER { get; set; }
        public string ROLE { get; set; }
        public long CFR_RECID { get; set; }
        public int REC_COUNT { get; set; }
    }
    
    public class CFRTakeoverClosure :CRFBase
    {
        //public long CFR_RECID { get; set; }
        public string USER_TYPE { get; set; }
        public string CHN_FIN_BANK { get; set; }
        public string CHN_FIN_BANK_CODE { get; set; }
        public string TP_COMMENT { get; set; }
        public string BAM_STATUS { get; set; }
        public string BAM_COMMENT { get; set; }
        public string BM_STATUS { get; set; }
        public string BM_COMMENT { get; set; }
        public string HO_STATUS { get; set; }
        public string HO_COMMENT { get; set; }
        public decimal OUTSTANDING { get; set; }
        public string CF_ACCOUNT_NO { get; set; }
        public string TO_BANK_NAME { get; set; }
        public string TO_BRANCH { get; set; }
    }

    public class AllDropDowns
    {
        public List<DropdownsList> Branches { get; set; }
        public List<DropdownsList> SalesChannel { get; set; }
        public List<DropdownsList> TypeOfFirm { get; set; }
        public List<DropdownsList> Years { get; set; }
        public List<DropdownsList> Banks { get; set; }
        public List<DropdownsList> ProductType { get; set; }
    }
    public class DropdownsList
    {
        public string DDL { get; set; }
        public string DDL_KEY { get; set; }
        public string DDL_VALUE { get; set; }
        public string ORDER_NO { get; set; }
    }
    public class GeoLocations
    {
        public string State { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public string PinCode { get; set; }
    }
    public class CRFMaster : CRFBase
    {
        public int STEP { get; set; }
        public string USER_TYPE { get; set; }
        public string FIRM_NAME { get; set; }
        public string HEADER { get; set; }
        public string BRANCH { get; set; }
        public string SALES_CHANNEL { get; set; }
        public string PAN_NO { get; set; }
        public string GST_NO { get; set; }
        public int STORE_NOS { get; set; }
        public List<string> FIRM_TYPE { get; set; }
        public string FIRMS_TYPE { get; set; }
        public string COMM_YEAR { get; set; }
        public string ASSOC_LG_YEAR { get; set; }
        public string OTHER_BRAND_YN { get; set; }
        public string OTHER_BRAND_DETAILS { get; set; }
        public string OTHER_BUSS_YN { get; set; }
        public string OTHER_BUSS_DETAILS { get; set; }
        public string CHN_FIN_BANK { get; set; }
        public decimal CF_LIMIT_REQ_AMT { get; set; }
        public string CF_REQ_DATE { get; set; }
        public string CURRENT_STATUS { get; set; }
        public string LAST_SELLING_YEAR { get; set; }
        public decimal TOTAL_LAST_SALE_AMT { get; set; }
        public int STOCK { get; set; }
        public decimal MKT_OUTSTANDING { get; set; }
        public decimal TOTAL_INVESTMENT { get; set; }
        public decimal LG_AR { get; set; }
        public decimal OTHER_LG_LOAN { get; set; }
        public decimal TOTAL_LIABILITY { get; set; }
        public decimal NET_INVEST { get; set; }
        public decimal NET_INVEST_PERCENT { get; set; }
        public string TP_STATUS { get; set; }
        public string TP_STATUS_DATE { get; set; }
        public decimal BAM_LIMIT_REQ_AMT { get; set; }
        public string BAM_STATUS { get; set; }
        public string BAM_STATUS_DATE { get; set; }
        public string BAM_COMMENT { get; set; }
        public decimal BM_LIMIT_REQ_AMT { get; set; }
        public string BM_STATUS { get; set; }
        public string BM_STATUS_DATE { get; set; }
        public string BM_COMMENT { get; set; }
        public string TO_MAIL_BANK { get; set; }
        public string CC_MAIL_LG { get; set; }
        public string HO_STATUS { get; set; }
        public string HO_STATUS_DATE { get; set; }
        public string HO_COMMENT { get; set; }
        public string BANK_STATUS { get; set; }
        public string BANK_STATUS_DATE { get; set; }
        public decimal BANK_APPROVAL_AMT { get; set; }
        public string CREATED_BY { get; set; }
        public string CREATION_DATE { get; set; }
        public string LAST_UPDATED_BY { get; set; }
        public string LAST_UPDATE_DATE { get; set; }
        public string LAST_UPDATE_PROCESS { get; set; }
        public string REQUEST_TYPE { get; set; }
        public string USE_FLAG { get; set; }
        public string EMAIL_SUBJECT { get; set; }
        public decimal OUTSTANDING { get; set; }
        public string CF_ACCOUNT_NO { get; set; }
        public decimal C_OUTSTANDING { get; set; }
        public string C_CF_ACCOUNT_NO { get; set; }
        public string EMAIL_REMARKS { get; set; }
        public decimal BANK_LIMIT { get; set; }
        public string BANK_CF_ACC_NO { get; set; }
        public string BANK_REMARKS { get; set; }
        public string TO_BANK_NAME { get; set; }
        public string TO_BRANCH { get; set; }

        public List<PARTNER_DETAILS> PARTNERS_DETAILS { get; set; }
        public List<PROD_VALUE> PROD_VALUE { get; set; }
        public List<ANNUAL_PROP_BUSS> ANNUAL_PROP_BUSS { get; set; }
    }
    
    public class LookUpMaster:CRFBase
    {
        public long LOOKUP_HEADERS_RECID { get; set; }
        public long LOOKUP_DETAILS_RECID { get; set; }
        public string LOOKUP_NAME { get; set; }
        public string LOOKUP_VALUE { get; set; }
        public string LOOKUP_DESCRIPTION { get; set; }
        public string USE_FLAG { get; set; }
    }

    public class PARTNER_DETAILS : CRFBase
    {
        public long PD_RECID { get; set; }
        public string PROP_NAME { get; set; }
        public string OFFC_EMAIL { get; set; }
        public string OFFC_MOB_NO { get; set; }
    }
    

    public class CFR_ADDRESS : CRFBase
    {
        public long CFRA_RECID { get; set; }
        public string ADDRESS1 { get; set; }
        public string ADDRESS2 { get; set; }
        public string ADDRESS3 { get; set; }
        public string ADDRESS4 { get; set; }
        public string CITY { get; set; }
        public string DISTRICT { get; set; }
        public string STATE { get; set; }
        public string PINCODE { get; set; }
    }
    

    public class PROD_VALUE : CRFBase
    {
        public long PV_RECID { get; set; }
        public string MONTH_YEAR { get; set; }
        public string PROD_TYPE { get; set; }
        public string PROD_PROP { get; set; }
        public decimal PROD_AMOUNT { get; set; }
    }



    public class ANNUAL_PROP_BUSS : CRFBase
    {
        public long APBL_RECID { get; set; }
        public string MONTH_YEAR { get; set; }
        public string PROD_TYPE { get; set; }
        public string PROD_PROP { get; set; }
        public decimal PROD_AMOUNT { get; set; }
    }
    

    public class CRFDocMaster : CRFBase
    {
        public long FD_RECID { get; set; }
        public string FILE_PATH { get; set; }
        public string DETAILS_TYPE { get; set; }
        public string CREATION_DATE { get; set; }
        public string CREATED_BY { get; set; }
    }

    public class CRFDocMasterSearch : CRFBase
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string CFRStatus { get; set; }
        public string RequestType { get; set; }
    }

    public class MailTemplate : CRFBase
    {
        public long MT_RECID { get; set; }
        public string Email { get; set; }
        public int DAYS_FROM { get; set; }
        public int DAYS_TO { get; set; }
        public string DOMAIN { get; set; }
        public string NOTIFICATION_EVENT { get; set; }
        public string MAIL_FROM { get; set; }
        public string MAIL_TO { get; set; }
        public string MAIL_CC { get; set; }
        public string MAIL_TIME { get; set; }
        public string SUBJECT { get; set; }
        public string MESSAGE { get; set; }
        public string USE_FLAG { get; set; }

    }

    public class UserRole : CRFBase
    {
        public string PARAM1 { get; set; }
        public string PARAM2 { get; set; }
        public string PARAM3 { get; set; }
        public string PARAM4 { get; set; }
        public string PARAM5 { get; set; }
    }
    public class RoleMaster_Model
    {
        public Int32 ROLE_RECID { get; set; }
        public string ROLE { get; set; }
        public string TYPE { get; set; }

    }
    public class RoleBranchMappingModel
    {
        public Int32? BR_RECID { get; set; }
        public string BRANCH_CODE { get; set; }
        public string ROLE { get; set; }
        public string USER_NAME { get; set; }
        public string USER_EMAIL { get; set; }
        public string TYPE { get; set; }
        public string USER { get; set; }
        public string REGION { get; set; }
        public Int32? ROW_INDEX { get; set; }


    }
  public class EmployeeModel
  {
    public virtual string Loginid { get; set; }
    public virtual string UserFullName { get; set; }
    public virtual string PasswordHash { get; set; }
    public virtual string Email { get; set; }
        public virtual string BRANCH { get; set; }
        public virtual string EmpType { get; set; }

  }
  public class Users
  {
    public virtual long UserId { get; set; }
    public virtual string Email { get; set; }
    public virtual bool EmailConfirmed { get; set; }
    public virtual string PasswordHash { get; set; }
    public virtual string SecurityStamp { get; set; }
    public virtual string PhoneNumber { get; set; }
    public virtual bool PhoneNumberConfirmed { get; set; }
    public virtual bool TwoFactorEnabled { get; set; }
    public virtual DateTime? LockoutEndDateUtc { get; set; }
    public virtual bool LockoutEnabled { get; set; }
    public virtual int AccessFailedCount { get; set; }
    public virtual string UserName { get; set; }
    public virtual string UserFullName { get; set; }
    public virtual bool isAuthorized { get; set; }
    public virtual bool InActive { get; set; }
    public virtual string CreatedBy { get; set; }
    public virtual DateTime? CreatedDate { get; set; }
    public virtual string UpdatedBy { get; set; }
    public virtual DateTime? UpdatedDate { get; set; }
    public virtual DateTime? ReleavingDate { get; set; }
    public virtual string UserType { get; set; }
    public virtual string UName { get; set; }
    public virtual long themeId { get; set; }
    public virtual long roleId { get; set; }
    public virtual string Currency { get; set; }
    public virtual string lastlogindate { get; set; }
    public virtual string islogged { get; set; }
    public virtual string fcmToken { get; set; }



  }
  public class LoginModel
  {
    public virtual string Loginid { get; set; }
    public virtual string Password { get; set; }
    public virtual string CHAIR { get; set; }
    public virtual string VERSION { get; set; }
  }
}
