using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Project_QLCN_65134116.Controllers
{
    public class BaseController_65134116 : Controller
    {
        protected bool IsAdmin()
        {
            return Session["Role"] != null && Session["Role"].ToString() == "Admin";
        }

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            string controller = filterContext.RouteData.Values["controller"].ToString();
            string action = filterContext.RouteData.Values["action"].ToString();

            // Cho phép Login & Register
            if (controller == "TaiKhoans_65134116" &&
                (action == "Login" || action == "Register_65134116"))
            {
                base.OnActionExecuting(filterContext);
                return;
            }

            // Chưa đăng nhập thì đá về Login
            if (Session["User"] == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary
                    {
                { "controller", "TaiKhoans_65134116" },
                { "action", "Login" }
                    }
                );
                return;
            }

            base.OnActionExecuting(filterContext);
        }


    }
}