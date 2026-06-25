using Project_QLCN_65134116.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;


namespace Project_QLCN_65134116.Controllers
{
    public class BangLuongs_65134116Controller : BaseController_65134116
    {
        private PROJECT_QLCN_65134116Entities db = new PROJECT_QLCN_65134116Entities();

        // GET: BangLuongs_65134116
        public ActionResult Index()
        {
            var bangLuong = db.BangLuongs
                .Include(b => b.CongNhan);

            return View(bangLuong.ToList());
        }

        // GET: BangLuong/Create
        public ActionResult Create()
        {
            // Chỉ Admin mới được lập bảng lương
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                return RedirectToAction("Index");
            }

            ViewBag.MaCongNhan = new SelectList(
                db.CongNhans,
                "MaCongNhan",
                "HoTen"
            );

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BangLuong bangLuong)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                return RedirectToAction("Index");
            }

            // ĐẾM SỐ NGÀY CÔNG TỪ CHẤM CÔNG
            int soNgayCong = db.ChamCongs.Count(c =>
                c.MaCongNhan == bangLuong.MaCongNhan
                && c.NgayLam.Month == bangLuong.Thang
                && c.NgayLam.Year == bangLuong.Nam
                && (c.TrangThai == "Đi làm" || c.TrangThai == "Đi trễ")
            );

            bangLuong.SoNgayCong = soNgayCong;

            // LƯU (TongLuong tự tính trong SQL)
            if (ModelState.IsValid)
            {
                db.BangLuongs.Add(bangLuong);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaCongNhan = new SelectList(
                db.CongNhans,
                "MaCongNhan",
                "HoTen",
                bangLuong.MaCongNhan
            );

            return View(bangLuong);
        }


        public ActionResult Details(int? id)
        {
            if (id == null)
                return HttpNotFound();

            var bangLuong = db.BangLuongs
                .Include(b => b.CongNhan)
                .FirstOrDefault(b => b.MaBangLuong == id);

            if (bangLuong == null)
                return HttpNotFound();

            return View(bangLuong);
        }

        public ActionResult Edit(int? id)
        {
            if (Session["Role"]?.ToString() != "Admin")
                return RedirectToAction("Index");

            var bangLuong = db.BangLuongs.Find(id);
            if (bangLuong == null)
                return HttpNotFound();

            return View(bangLuong);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BangLuong model)
        {
            if (Session["Role"]?.ToString() != "Admin")
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
                return View(model);

            var bl = db.BangLuongs.Find(model.MaBangLuong);
            if (bl == null)
                return HttpNotFound();

            bl.SoNgayCong = model.SoNgayCong;
            bl.LuongCoBan = model.LuongCoBan;
            bl.PhuCap = model.PhuCap;
            bl.Thuong = model.Thuong;
            bl.KhauTru = model.KhauTru;
            bl.GhiChu = model.GhiChu;

            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int? id)
        {
            if (Session["Role"]?.ToString() != "Admin")
                return RedirectToAction("Index");

            var bl = db.BangLuongs
                .Include(b => b.CongNhan)
                .FirstOrDefault(b => b.MaBangLuong == id);

            if (bl == null)
                return HttpNotFound();

            return View(bl);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var bl = db.BangLuongs.Find(id);
            db.BangLuongs.Remove(bl);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}