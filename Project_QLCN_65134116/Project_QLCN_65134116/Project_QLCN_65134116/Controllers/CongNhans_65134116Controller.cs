using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Project_QLCN_65134116.Models;
using System.IO;

namespace Project_QLCN_65134116.Controllers
{
    public class CongNhans_65134116Controller : BaseController_65134116
    {
        private PROJECT_QLCN_65134116Entities db = new PROJECT_QLCN_65134116Entities();

        //Tìm kiếm
        public ActionResult TimKiem_65134116()
        {
            ViewBag.MaBoPhan = new SelectList(db.BoPhans, "MaBoPhan", "TenBoPhan");
            ViewBag.MaChuyenMon = new SelectList(db.ChuyenMons, "MaChuyenMon", "TenChuyenMon");

            return View(db.CongNhans
                .Include(c => c.BoPhan)
                .Include(c => c.ChuyenMon)
                .ToList());
        }


        [HttpPost]
        public ActionResult TimKiem_65134116(
            string hoTen,
            bool? gioiTinh,
            string quocGia,
            int? maBoPhan,
            int? maChuyenMon)
        {
            var query = db.CongNhans
                .Include(c => c.BoPhan)
                .Include(c => c.ChuyenMon)
                .AsQueryable();

            if (!string.IsNullOrEmpty(hoTen))
                query = query.Where(c => c.HoTen.Contains(hoTen));

            if (gioiTinh != null)
                query = query.Where(c => c.GioiTinh == gioiTinh);

            if (!string.IsNullOrEmpty(quocGia))
                query = query.Where(c => c.QuocGia.Contains(quocGia));

            if (maBoPhan != null)
                query = query.Where(c => c.MaBoPhan == maBoPhan);

            if (maChuyenMon != null)
                query = query.Where(c => c.MaChuyenMon == maChuyenMon);

            ViewBag.MaBoPhan = new SelectList(db.BoPhans, "MaBoPhan", "TenBoPhan");
            ViewBag.MaChuyenMon = new SelectList(db.ChuyenMons, "MaChuyenMon", "TenChuyenMon");

            return View(query.ToList());
        }



        // GET: CongNhans_65134116
        public ActionResult Index()
        {
            var congNhans = db.CongNhans.Include(c => c.BoPhan).Include(c => c.ChuyenMon);
            return View(congNhans.ToList());
        }

        // GET: CongNhans_65134116/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CongNhan congNhan = db.CongNhans.Find(id);
            if (congNhan == null)
            {
                return HttpNotFound();
            }
            return View(congNhan);
        }

        // GET: CongNhans_65134116/Create
        public ActionResult Create()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Index");
            }

            ViewBag.MaBoPhan = new SelectList(db.BoPhans, "MaBoPhan", "TenBoPhan");
            ViewBag.MaChuyenMon = new SelectList(db.ChuyenMons, "MaChuyenMon", "TenChuyenMon");
            return View();
        }

        // POST: CongNhans_65134116/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaCongNhan,HoTen,NgaySinh,GioiTinh,QuocGia,SoDienThoai,Email,DiaChi,NgayVaoLam,MaChuyenMon,MaBoPhan,AnhDaiDien,GhiChu")] CongNhan congNhan)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Index");
            }

            var file = Request.Files["Avatar"];
            if (file != null && file.ContentLength > 0)
            {
                string fileName = Path.GetFileName(file.FileName);
                string path = Path.Combine(Server.MapPath("~/Images"), fileName);
                file.SaveAs(path);
                congNhan.AnhDaiDien = fileName;
            }

            if (ModelState.IsValid)
            {
                db.CongNhans.Add(congNhan);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaBoPhan = new SelectList(db.BoPhans, "MaBoPhan", "TenBoPhan", congNhan.MaBoPhan);
            ViewBag.MaChuyenMon = new SelectList(db.ChuyenMons, "MaChuyenMon", "TenChuyenMon", congNhan.MaChuyenMon);
            return View(congNhan);
        }

        // GET: CongNhans_65134116/Edit/5
        public ActionResult Edit(int? id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Index");
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CongNhan congNhan = db.CongNhans.Find(id);
            if (congNhan == null)
            {
                return HttpNotFound();
            }
            ViewBag.MaBoPhan = new SelectList(db.BoPhans, "MaBoPhan", "TenBoPhan", congNhan.MaBoPhan);
            ViewBag.MaChuyenMon = new SelectList(db.ChuyenMons, "MaChuyenMon", "TenChuyenMon", congNhan.MaChuyenMon);
            return View(congNhan);
        }

        // POST: CongNhans_65134116/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CongNhan model)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.MaBoPhan = new SelectList(db.BoPhans, "MaBoPhan", "TenBoPhan", model.MaBoPhan);
                ViewBag.MaChuyenMon = new SelectList(db.ChuyenMons, "MaChuyenMon", "TenChuyenMon", model.MaChuyenMon);
                return View(model);
            }

            // 1. LẤY BẢN GHI CŨ TỪ DB
            var congNhan = db.CongNhans.Find(model.MaCongNhan);
            if (congNhan == null)
                return HttpNotFound();

            // 2. CẬP NHẬT DỮ LIỆU THƯỜNG
            congNhan.HoTen = model.HoTen;
            congNhan.NgaySinh = model.NgaySinh;
            congNhan.GioiTinh = model.GioiTinh;
            congNhan.QuocGia = model.QuocGia;
            congNhan.SoDienThoai = model.SoDienThoai;
            congNhan.Email = model.Email;
            congNhan.DiaChi = model.DiaChi;
            congNhan.NgayVaoLam = model.NgayVaoLam;
            congNhan.MaBoPhan = model.MaBoPhan;
            congNhan.MaChuyenMon = model.MaChuyenMon;
            congNhan.GhiChu = model.GhiChu;

            // 3. XỬ LÝ ẢNH (NẾU CÓ UPLOAD MỚI)
            var file = Request.Files["Avatar"];
            if (file != null && file.ContentLength > 0)
            {
                string fileName = Path.GetFileName(file.FileName);
                string path = Path.Combine(Server.MapPath("~/Images"), fileName);
                file.SaveAs(path);

                congNhan.AnhDaiDien = fileName;
            }

            // 4. LƯU
            db.SaveChanges();
            return RedirectToAction("Index");
        }


        // GET: CongNhans_65134116/Delete/5
        public ActionResult Delete(int? id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Index");
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CongNhan congNhan = db.CongNhans.Find(id);
            if (congNhan == null)
            {
                return HttpNotFound();
            }
            return View(congNhan);
        }

        // POST: CongNhans_65134116/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Index");
            }

            CongNhan congNhan = db.CongNhans.Find(id);
            db.CongNhans.Remove(congNhan);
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
