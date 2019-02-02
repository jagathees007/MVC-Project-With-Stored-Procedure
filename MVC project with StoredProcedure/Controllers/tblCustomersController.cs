using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.ComponentModel;
using MVC_project_with_StoredProcedure;
using MVC_project_with_StoredProcedure.Models;
using System.IO;

namespace MVC_project_with_StoredProcedure.Controllers
{
    public class tblCustomersController : Controller
    {
        private Bank_DatabaseEntities8 db = new Bank_DatabaseEntities8();


        [AllowAnonymous]

        // GET: tblCustomers
        public ActionResult Index()
        {
            var tblCustomers = db.tblCustomers.Include(t => t.tblGender).Include(t => t.tblNative).Include(t => t.tblNominee);
            return View(tblCustomers.ToList());
        }

        public ActionResult Index_TableView()
        {
            var tblCustomers = db.tblCustomers.Include(t => t.tblGender).Include(t => t.tblNative).Include(t => t.tblNominee);
            return View(tblCustomers.ToList());
        }

        // GET: tblCustomers/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tblCustomer tblCustomer = db.tblCustomers.Find(id);
            if (tblCustomer == null)
            {
                return HttpNotFound();
            }
            return View(tblCustomer);
        }

        // GET: tblCustomers/Create
        public ActionResult Create()
        {

            var lang = db.tblAccountTypes.ToList();

            List<SelectListItem> langs = new List<SelectListItem>();
            foreach(var a in lang)
            {
                var item = new SelectListItem
                {
                    Text = a.AccountTypeName,
                    Value = a.AccountTypeID.ToString()
                };
                langs.Add(item);
            }
            MultiSelectList accountlist = new MultiSelectList(langs.OrderBy(i => i.Text), "Value", "Text");


            CustomerViewModel cvm = new CustomerViewModel()
            {
                AccountTabs = accountlist

            };
            ViewBag.CustomerGender = new SelectList(db.tblGenders, "GenderID_Pk", "GenderName");
            ViewBag.CustomerNative = new SelectList(db.tblNatives, "NativeID_Pk", "NativeName");
            ViewBag.Nominee = new SelectList(db.tblNominees, "NomineeID_Pk", "NomineeName");
            return View(cvm);

        }

        // POST: tblCustomers/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CustomerViewModel ViewModelObject)
        {
            if (ModelState.IsValid)
            {


                string fileName = Path.GetFileNameWithoutExtension(ViewModelObject.ImageFile.FileName);
                string extension = Path.GetExtension(ViewModelObject.ImageFile.FileName);
                fileName = fileName + DateTime.Now.ToString("yymmdd") + extension;
                string imgpath = "~/Image/" + fileName;
                ViewBag.imgpath = imgpath;
                ViewModelObject.ImagePath = imgpath;
                fileName = Path.Combine(Server.MapPath("~/Image/"), fileName);
                ViewModelObject.ImageFile.SaveAs(fileName);
                

                if (ViewModelObject.AccountTypeID1 != null)
                {
                    /***MultiSelectList code***/
                    foreach (var item in ViewModelObject.AccountTypeID1)
                    {

                        db.InsertCustomerProcedure(

                            ViewModelObject.CustomerName,
                            ViewModelObject.CustomerAge,
                            ViewModelObject.CustomerContactNumber,
                            ViewModelObject.CustomerAddress,
                            ViewModelObject.CustomerGender,
                            ViewModelObject.CustomerNative,
                            ViewModelObject.Nominee,
                            ViewModelObject.ImagePath,
                            item);
                    }
                }

                db.SaveChanges();

             
            }


            ViewBag.CustomerGender = new SelectList(db.tblGenders, "GenderID_Pk", "GenderName");
            ViewBag.CustomerNative = new SelectList(db.tblNatives, "NativeID_Pk", "NativeName");
            ViewBag.Nominee = new SelectList(db.tblNominees, "NomineeID_Pk", "NomineeName");

            return RedirectToAction("Index");

        }
           
            
        [Authorize(Roles ="Admin")]

        // GET: tblCustomers/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }


            var  s = db.tblCustomers.Find(id);

            IList<tblAccountType> f = db.tblAccountTypes.ToList();
            CustomerViewModel cvm = new CustomerViewModel();
            cvm.CustomerID = s.CustomerID;
            cvm.CustomerName = s.CustomerName;
            cvm.CustomerAge = s.CustomerAge;
            cvm.CustomerAddress = s.CustomerAddress;
            cvm.CustomerContactNumber = s.CustomerContactNumber;
            cvm.CustomerGender = s.CustomerGender.Value;
            cvm.CustomerNative = s.CustomerNative.Value;
            cvm.Nominee = s.Nominee.Value;
            cvm.ImagePath = s.ImagePath;
            cvm.SelectedAccountTypes = s.tblAccountToCustomers.Select(x => x.AccountTypeID_Pk);
            cvm.AccountTabs = f.Select(x => new SelectListItem
            {
                Value = x.AccountTypeID.ToString(),
                Text = x.AccountTypeName
            }).ToList();
            ViewBag.CustomerGender = new SelectList(db.tblGenders, "GenderID_Pk", "GenderName");
            ViewBag.CustomerNative = new SelectList(db.tblNatives, "NativeID_Pk", "NativeName");
            ViewBag.Nominee = new SelectList(db.tblNominees, "NomineeID_Pk", "NomineeName");
            return View(cvm);
        }


        [Authorize(Roles = "Admin")]
        // POST: tblCustomers/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CustomerViewModel cvm)
        {
            if (ModelState.IsValid)
            {

                tblCustomer c = new tblCustomer();
                c.CustomerName = cvm.CustomerName;
                c.CustomerAge = cvm.CustomerAge;
                c.CustomerContactNumber = cvm.CustomerContactNumber;
                c.CustomerGender = cvm.CustomerGender;
                c.CustomerNative = cvm.CustomerNative;
                c.Nominee = cvm.Nominee;
                c.CustomerAddress = cvm.CustomerAddress;

                if (cvm.ImageFile != null)
                {
                    string fileName = Path.GetFileNameWithoutExtension(cvm.ImageFile.FileName);
                    string extension = Path.GetExtension(cvm.ImageFile.FileName);
                    fileName = fileName + DateTime.Now.ToString("yymmdd") + extension;
                    string imgpath = "~/Image/" + fileName;
                    ViewBag.imgpath = imgpath;
                    cvm.ImagePath = imgpath;
                    fileName = Path.Combine(Server.MapPath("~/Image/"), fileName);
                    cvm.ImageFile.SaveAs(fileName);

                }

                var updatedAccounts = new HashSet<int>(cvm.SelectedAccountTypes);


                db.DeleteAccountToCustomerProcedure(cvm.CustomerID);


                db.UpdateCustomerProcedure(cvm.CustomerName, cvm.CustomerAge, cvm.CustomerContactNumber, cvm.CustomerAddress, cvm.CustomerGender, cvm.CustomerNative, cvm.Nominee, cvm.ImagePath, cvm.CustomerID, cvm.CustomerID);
                var test = db.tblAccountTypes.ToList();
                foreach (tblAccountType x in test)
                {
                    if (updatedAccounts.Contains(x.AccountTypeID))
                    {
                        db.InsertAccountToCustomerProcedure(cvm.CustomerID, x.AccountTypeID);
                    }
                }
                db.SaveChanges();
            }
                
            ViewBag.CustomerGender = new SelectList(db.tblGenders, "GenderID_Pk", "GenderName");
            ViewBag.CustomerNative = new SelectList(db.tblNatives, "NativeID_Pk", "NativeName");
            ViewBag.Nominee = new SelectList(db.tblNominees, "NomineeID_Pk", "NomineeName");
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        // GET: tblCustomers/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            tblCustomer tblCustomer = db.tblCustomers.Find(id);
            if (tblCustomer == null)
            {
                return HttpNotFound();
            }
            return View(tblCustomer);
        }

        [Authorize(Roles = "Admin")]
        // POST: tblCustomers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            tblCustomer tblCustomer = db.tblCustomers.Find(id);
          
            db.DeleteCustomerProcedure(id);
            db.DeleteAccountToCustomerProcedure(id);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
