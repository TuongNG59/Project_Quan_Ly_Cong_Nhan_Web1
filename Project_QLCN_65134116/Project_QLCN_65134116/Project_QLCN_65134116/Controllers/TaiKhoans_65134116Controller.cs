using Project_QLCN_65134116.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Project_QLCN_65134116.Controllers
{
    public class TaiKhoans_65134116Controller : BaseController_65134116
    {

        private PROJECT_QLCN_65134116Entities db = new PROJECT_QLCN_65134116Entities();
        // GET: TaiKhoans_65134116
        public ActionResult Index()
        {
            return View();
        }

        // GET: Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public ActionResult Login(string tenDangNhap, string matKhau)
        {
            var tk = db.TaiKhoan_65134116
                .FirstOrDefault(x => x.TenDangNhap == tenDangNhap && x.MatKhau == matKhau);

            if (tk != null)
            {
                // Lưu Session
                Session["User"] = tk.TenDangNhap;
                Session["Role"] = tk.VaiTro;
                Session["HoTen"] = tk.HoTen;

                return RedirectToAction("Index", "CongNhans_65134116");
            }

            ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu";
            return View();
        }

        // Logout
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }


        public ActionResult Register_65134116()
        {
            // Chỉ Admin mới được tạo tài khoản
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                return RedirectToAction("Login");
            }
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register_65134116(string username, string password, string role)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                return RedirectToAction("Login");
            }

            // Kiểm tra trùng tài khoản
            var check = db.TaiKhoan_65134116
                          .FirstOrDefault(x => x.TenDangNhap == username);

            if (check != null)
            {
                ViewBag.Error = "Tên đăng nhập đã tồn tại";
                return View();
            }

            TaiKhoan_65134116 tk = new TaiKhoan_65134116
            {
                TenDangNhap = username,
                MatKhau = password,
                VaiTro = role
            };

            db.TaiKhoan_65134116.Add(tk);
            db.SaveChanges();

            return RedirectToAction("Index", "CongNhans_65134116");
        }


    }
}