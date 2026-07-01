using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DisplayTrackingSystem.Models
{
  public class Master
  {
    public int ID { get; set; }
    public string Category_name { get; set; }
    public string  Cat_Code { get; set; }
    public string  Description { get; set; }
    public string  Use_Flag { get; set; }
    public string Created_By { get; set; }
    public string  Created_date { get; set; }
    public string Updated_By { get; set; }
    public DateTime Updated_Date { get; set; }

  }

  public class SubCategory
  {
    public int Sub_Recid { get; set; }
    public string Category_name { get; set; }
    public string SubCategory_name { get; set; }
    public string SubCat_Code { get; set; }
    public string  SubCat_Description { get; set; }
    public string Use_Flag { get; set; }
    public string Created_By { get; set; }
    public DateTime Created_date { get; set; }
    public string Updated_By { get; set; }
    public DateTime Updated_Date { get; set; }
    public int category_Code { get; set; }

  }
public class Model
  {
    public int Model_Code { get; set; }
    public string  Model_Name { get; set; }
    //public string SubCat_Name { get; set; }
    //public string Cat_Name { get; set; }
    public string Size_Capacity { get; set; }
    public int Product_Code { get; set; }
    public string Createdby { get; set; }
    public DateTime Created_date { get; set; }
    public string Updated_By { get; set; }
    public DateTime Updated_Date { get; set; }
    public string Use_Flag { get; set; }

  }
  public class Region
  {
    public int Region_id { get; set; }
    public int Zone_id { get; set; }
    public string  Region_name { get; set; }
    public string Createdby { get; set; }
    public DateTime Created_date { get; set; }
    public string Updated_By { get; set; }
    public DateTime Updated_Date { get; set; }
    public string Use_Flag { get; set; }

  }
  public class Zone
  {
    public int ZoneId { get; set; }
    public string Zone_name { get; set; }
    public string Createdby { get; set; }
    public DateTime Created_date { get; set; }
    public string Updated_By { get; set; }
    public DateTime Updated_Date { get; set; }
    public string Use_Flag { get; set; }
  }

  public class Branch
  {
    public int BranchId { get; set; }
    public int RegionId { get; set; }
    public int ZoneId { get; set; }
    public string Branchcode { get; set; }
    public string Branch_name { get; set; }
    public string Created_By { get; set; }
    public DateTime Created_date { get; set; }
    public string Updated_By { get; set; }
    public DateTime Updated_Date { get; set; }
    public string Use_Flag { get; set; }

  }

  public class Channel
  {
    public int ChannelId { get; set; }
    public string Channel_name { get; set; }
    public string Channel_code { get; set; }
    public string Created_By { get; set; }
    public DateTime Created_date { get; set; }
    public string Updated_By { get; set; }
    public DateTime Updated_Date { get; set; }
    public string Use_Flag { get; set; }

  }
  public class Grade
  {
    public int GradeId { get; set; }
    public string Grade_name { get; set; }
    public string Grade_code { get; set; }
    public string Created_By { get; set; }
    public DateTime Created_date { get; set; }
    public string Updated_By { get; set; }
    public DateTime Updated_Date { get; set; }
    public string Use_Flag { get; set; }

  }
  public class LookUpRole {
    public int RoleId { get; set; }
    public string Role { get; set; }


  }

  public class User
  {
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; }
    public string BranchId { get; set; }
    public string EmailId { get; set; }
    public string RolelId { get; set; }
    public string Password { get; set; }
    public string BranchName { get; set; }
    public string FullName { get; set; }
    public string MobileNo { get; set; }
    public string Description { get; set; }
    public string Created_By { get; set; }
    public DateTime Created_date { get; set; }
    public string Updated_By { get; set; }
    public DateTime Updated_Date { get; set; }
    public string Use_Flag { get; set; }

        public string Zone { get; set; }
        public string Region { get; set; }

    }

    public class getUsersDetails  
    {
        public virtual string userId { get; set; }
        public virtual string employeeCode { get; set; }
        public virtual string name { get; set; }
        public virtual string emailId { get; set; }
        public virtual string contactNumber { get; set; }
        public virtual string auCode { get; set; }
        public virtual string branch { get; set; }
        public virtual string siteCode { get; set; }
        public virtual string designation { get; set; }
        public virtual string department { get; set; }
        public virtual string role { get; set; }
        public virtual string status { get; set; }
        public virtual string isLocked { get; set; }
        public DateTime? lockedDate { get; set; }
        public virtual string lastLogin { get; set; }
        public virtual string createdBy { get; set; }
        public DateTime? creationDate { get; set; }
        public virtual string lastUpdatedBy { get; set; }
        public DateTime? lastUpdateDate { get; set; }

    }
}
