using AuthorizeFilter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace AuthorizeFilter.Controllers
{
    public class LoginController : Controller
    {
        LoginDBEntities db = new LoginDBEntities();
        // GET: Login
        [AllowAnonymous]
        public ActionResult Index()
        {
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public ActionResult Index(Login l, string ReturnUrl)
        {
            if (IsValid(l) == true)
            {
                FormsAuthentication.SetAuthCookie(l.Username, false);
                Session["Username"] = l.Username.ToString();
                if (ReturnUrl != null)
                {
                    return Redirect(ReturnUrl);
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                return View();
            }

        }
        public bool IsValid(Login l)
        {
            var credientials = db.Logins.Where(model => model.Username == l.Username && model.Password == l.Password).FirstOrDefault();
            if(credientials!=null)
            {
                return (l.Username == credientials.Username && l.Password == credientials.Password);
            }
            else
            {
                return false;
            }
            
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session["Username"] = null;
            return RedirectToAction("Index", "Home");
        }
    }

}