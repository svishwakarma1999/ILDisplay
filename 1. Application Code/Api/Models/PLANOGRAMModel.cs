using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DisplayTrackingSystem.Models
{
    public class PLANOGRAMModel
    {
        public int Id { get; set; }

        public string Entry_Date { get; set; }
        public string BILL_TO_CODE { get; set; }
        public string GTM_CODE { get; set; }
        public int Product_Id { get; set; }
        public int Size_Capacity { get; set; }

        public int Model { get; set; }

        public string ModelId { get; set; }

        public string Branch_Id { get; set; }
    public string Quantity { get; set; }
        public string Validity_Date { get; set; }

    public string Create_By { get; set; }

        public string BAM_ID { get; set; }
        public string BM_ID { get; set; }
        public string RBH_ID { get; set; }
    }

    public class PLANOGRAM_ModelList
    {
        public int Model_Id { get; set; }

        public int Model_Name { get; set; }
    }


    }
