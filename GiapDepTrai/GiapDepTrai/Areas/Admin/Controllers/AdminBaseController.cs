using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using GiapDepTrai.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace GiapDepTrai.Areas.Admin.Controllers
{
    public abstract class AdminBaseController : Controller
    {
        private readonly QlChuoiNhaHang1Context _context;
        protected AdminBaseController(QlChuoiNhaHang1Context context){
            _context = context;
        }
        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            // Lấy EmployeeID và BranchID từ Session
            var employeeId = HttpContext.Session.GetInt32("EmployeeID");
            var branchId = HttpContext.Session.GetInt32("BranchID");

            // Thiết lập Session nếu chưa có hoặc cần cập nhật
            if (employeeId.HasValue)
            {
                var employee = _context.TblEmployees.FirstOrDefault(e => e.EmployeeId == employeeId.Value);
                if (employee != null)
                {
                    HttpContext.Session.SetString("Home_EmployeeIMG", employee.Img ?? "/images/default-employee.jpg");
                    HttpContext.Session.SetString("Home_EmployeeName", employee.FullName ?? "Unknown");
                }
                else
                {
                    // Nếu không tìm thấy nhân viên, đặt giá trị mặc định
                    HttpContext.Session.SetString("Home_EmployeeIMG", "/images/default-employee.jpg");
                    HttpContext.Session.SetString("Home_EmployeeName", "Unknown");
                }
            }
            else
            {
                // Nếu không có EmployeeID, đặt giá trị mặc định
                HttpContext.Session.SetString("Home_EmployeeIMG", "/images/default-employee.jpg");
                HttpContext.Session.SetString("Home_EmployeeName", "Unknown");
            }

            if (branchId.HasValue)
            {
                var branch = _context.TblBranches.FirstOrDefault(b => b.BranchId == branchId.Value);
                if (branch != null)
                {
                    HttpContext.Session.SetString("Home_BranchName", branch.BranchName ?? "Unknown");
                }
                else
                {
                    HttpContext.Session.SetString("Home_BranchName", "Unknown");
                }
            }
            else
            {
                HttpContext.Session.SetString("Home_BranchName", "Unknown");
            }
        }
    }
}