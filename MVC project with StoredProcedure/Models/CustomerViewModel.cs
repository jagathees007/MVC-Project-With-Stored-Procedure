using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_project_with_StoredProcedure.Models
{
    public class CustomerViewModel
    {

        public tblCustomer tblCustomer { get; set; }
        public int CustomerID { get; set; }
        public int? CustomerAge  { get; set; }
        public string CustomerName { get; set; }
        public string CustomerContactNumber { get; set; }
        public string CustomerAddress { get; set; }
        public int CustomerGender { get; set; }
        public int CustomerNative { get; set; }

        public int Nominee { get; set; }
        public string ImagePath { get; set; }
        public HttpPostedFileBase ImageFile { get; set; }


        public int[] AccountTypeID1 { get; set; }

        public IEnumerable<int> SelectedAccountTypes { get; set; }

        public int GenderID_Pk { get; set; }

        public int NativeID_Pk { get; set; }

        public int NomineeID_Pk { get; set; }

        public IEnumerable<SelectListItem> AccountTabs { get; set; }




    }
}