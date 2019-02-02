using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace MVC_project_with_StoredProcedure.Controllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        // GET: Login
        public ActionResult Index()
        {


            return View();
        }


        [HttpPost]
        public ActionResult Index(tbllogin l)
        {
            Bank_DatabaseEntities8 be = new Bank_DatabaseEntities8();

            var count = be.tbllogins.Where(x => x.UserName == l.UserName && x.Password == l.Password).Count();
            if (count == 0)
            {
                ViewBag.msg = "Invalid Credentials!! Try Again!!";
                return View();
            }
            else
            {

                FormsAuthentication.SetAuthCookie(l.UserName, false);
                return RedirectToAction("Index", "tblCustomers");
            }


        }

        public ActionResult logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Login");
        }

    }
}