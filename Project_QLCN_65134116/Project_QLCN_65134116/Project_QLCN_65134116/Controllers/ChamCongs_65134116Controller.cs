using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Project_QLCN_65134116.Models;

namespace Project_QLCN_65134116.Controllers
{
    public class ChamCongs_65134116Controller : BaseController_65134116
    {
        private PROJECT_QLCN_65134116Entities db = new PROJECT_QLCN_65134116Entities();

        // GET: ChamCongs_65134116
        public ActionResult Index()
        {
            ViewBag.MaCongNhan = new SelectList(db.CongNhans, "MaCongNhan", "HoTen");

            var chamCong = db.ChamCongs
                .Include(c => c.CongNhan)
                .OrderByDescending(c => c.NgayLam)
                .ToList();

            return View(chamCong);
        }
        [HttpPost]
        public ActionResult Index(
            DateTime? ngayLam,
            int? maCongNhan,
            string trangThai)
        {
            var query = db.ChamCongs
                .Include(c => c.CongNhan)
                .AsQueryable();

            if (ngayLam != null)
                query = query.Where(c => c.NgayLam == ngayLam);

            if (maCongNhan != null)
                query = query.Where(c => c.MaCongNhan == maCongNhan);

            if (!string.IsNullOrEmpty(trangThai))
                query = query.Where(c => c.TrangThai == trangThai);

            ViewBag.MaCongNhan = new SelectList(db.CongNhans, "MaCongNhan", "HoTen");

            return View(query.OrderByDescending(c => c.NgayLam).ToList());
        }
        // GET: ChamCongs_65134116/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var chamCong = db.ChamCongs
                .Include(c => c.CongNhan)
                .FirstOrDefault(c => c.MaChamCong == id);

            if (chamCong == null)
                return HttpNotFound();

            return View(chamCong);
        }

        // GET: ChamCongs_65134116/Create
        public ActionResult Create()
        {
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

        // POST: ChamCongs_65134116/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaChamCong,MaCongNhan,NgayLam,GioVao,GioRa,TrangThai,GhiChu")] ChamCong chamCong)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                return RedirectToAction("Index");
            }

            // TỰ ĐỘNG XÁC ĐỊNH TRẠNG THÁI
            if (chamCong.GioVao.HasValue)
            {
                if (chamCong.GioVao.Value > new TimeSpan(8, 0, 0))
                    chamCong.TrangThai = "Đi trễ";
                else
                    chamCong.TrangThai = "Đi làm";
            }
            else
            {
                chamCong.TrangThai = "Nghỉ";
            }

            if (ModelState.IsValid)
            {
                db.ChamCongs.Add(chamCong);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaCongNhan = new SelectList(
                db.CongNhans,
                "MaCongNhan",
                "HoTen",
                chamCong.MaCongNhan
            );

            return View(chamCong);
        }

        // GET: ChamCongs_65134116/Edit/5
        public ActionResult Edit(int? id)
        {
            if (Session["Role"].ToString() != "Admin")
                return RedirectToAction("Index");

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var chamCong = db.ChamCongs.Find(id);
            if (chamCong == null)
                return HttpNotFound();

            ViewBag.MaCongNhan = new SelectList(
                db.CongNhans,
                "MaCongNhan",
                "HoTen",
                chamCong.MaCongNhan
            );

            return View(chamCong);
        }

        // POST: ChamCongs_65134116/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ChamCong model)
        {
            if (Session["Role"].ToString() != "Admin")
                return RedirectToAction("Index");

            var chamCong = db.ChamCongs.Find(model.MaChamCong);
            if (chamCong == null)
                return HttpNotFound();

 
            chamCong.NgayLam = model.NgayLam;
            chamCong.GioVao = model.GioVao;
            chamCong.GioRa = model.GioRa;
            chamCong.GhiChu = model.GhiChu;

            // Xác định trạng thái
            if (model.GioVao == null)
                chamCong.TrangThai = "Nghỉ";
            else if (model.GioVao > new TimeSpan(8, 0, 0))
                chamCong.TrangThai = "Đi trễ";
            else
                chamCong.TrangThai = "Đi làm";

            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: ChamCongs_65134116/Delete/5
        public ActionResult Delete(int? id)
        {
            if (Session["Role"].ToString() != "Admin")
                return RedirectToAction("Index");

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var chamCong = db.ChamCongs
                .Include(c => c.CongNhan)
                .FirstOrDefault(c => c.MaChamCong == id);

            if (chamCong == null)
                return HttpNotFound();

            return View(chamCong);
        }

        // POST: ChamCongs_65134116/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["Role"].ToString() != "Admin")
                return RedirectToAction("Index");

            var chamCong = db.ChamCongs.Find(id);
            db.ChamCongs.Remove(chamCong);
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
