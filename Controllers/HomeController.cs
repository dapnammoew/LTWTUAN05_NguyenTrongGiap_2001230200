using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Bai1.Models;
using Bai1.ViewModels;

namespace Bai1.Controllers
{
    public class HomeController : Controller
    {
        //
        // GET: /Home/
        DuLieu csdl = new DuLieu();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult HienThiNhanVien()
        {
            List<Employee> dsnv = csdl.dsNV;
            return View(dsnv);
        }
        public ActionResult HienThiPhongBan()
        {
            List<Department> ds = csdl.dsPhongBan;
            return View(ds);
        }
        [HttpGet]
        public ActionResult Detail_PhongBan(int id)
        {
            DepartmentViewModel department = new DepartmentViewModel();
            Department ds = csdl.ChiTietPhongBan(id);
            List<Employee> dsnv = csdl.DanhSachNhanVienTheoMaPhong(id);
            department.Department = ds;
            department.Employees = dsnv;
            return View(department);
        }
        [HttpGet]
        public ActionResult AddNew_PhongBan()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddNew_PhongBan(string Id, string Name)
        {
            Department department = new Department();
            department.MaPg = int.Parse(Id);
            department.TenPhong = Name;
            bool result = csdl.ThemPhongBan(department);
            ViewBag.Message = result == true ? "SUCCESS" : "FAILURE";
            return View();
        }

        [HttpGet]
        public ActionResult Edit_PhongBan(int id)
        {
            Department ds = csdl.ChiTietPhongBan(id);
            return View(ds);
        }

        [HttpPost]
        public ActionResult Edit_PhongBan(string Id, string Name)
        {
            Department department = new Department();
            department.MaPg = int.Parse(Id);
            department.TenPhong = Name;
            bool result = csdl.CapNhatPhongBan(department);

            ViewBag.Message = result == true ? "SUCCESS" : "FAILURE";
            return View(department);
        }

        [HttpGet]
        public ActionResult Delete_PhongBan(int id)
        {
            bool result = csdl.XoaPhongBan(id);

        //    ViewBag.Message = result == true ? "SUCCESS" : "FAILURE";
            return RedirectToAction("HienThiPhongBan","Home");
        }
    }
}
