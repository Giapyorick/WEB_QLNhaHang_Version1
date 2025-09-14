using GiapDepTrai.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GiapDepTrai.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OrderController : AdminBaseController
    {
        private readonly QlChuoiNhaHang1Context _context;

        public OrderController(QlChuoiNhaHang1Context context): base(context)
        {
            _context = context;
        }

        private void LayDL()
        {
            var employee = _context.TblEmployees
                .Select(s => new SelectListItem
                {
                    Value = s.EmployeeId.ToString(),
                    Text = s.FullName
                }).ToList();

            var table = _context.TblTables
                .Select(s => new SelectListItem
                {
                    Value = s.TableId.ToString(),
                    Text = s.TableName
                }).ToList();

            var menuItem = _context.TblMenuItems
                .Select(s => new SelectListItem
                {
                    Value = s.MenuItemId.ToString(),
                    Text = s.ItemName
                }).ToList();

            var branch = _context.TblBranches
                .Select(s => new SelectListItem
                {
                    Value = s.BranchId.ToString(),
                    Text = s.BranchName
                }).ToList();

            ViewBag.Order_Employee = new SelectList(employee, "Value", "Text");
            ViewBag.Order_Table = new SelectList(table, "Value", "Text");
            ViewBag.Order_MenuItem = new SelectList(menuItem, "Value", "Text");
            ViewBag.Order_Branch = new SelectList(branch, "Value", "Text");
        }
        public IActionResult ChooseTable()
        {
            ViewBag.Order_EmployeeID_ChooseTB = HttpContext.Session.GetInt32("EmployeeID");
            ViewBag.Order_BranchID_ChooseTB = HttpContext.Session.GetInt32("BranchID");
            var table = _context.TblTables.Include(m => m.TableType).ToList();
            if (TempData["AlertMessage"] != null)
            {
                ViewBag.AlertMessage = TempData["AlertMessage"];
            }
            return View(table);
        }
        public void SetDefault(int tableId, int employeeId, int branchId)
        {
            var employee = _context.TblEmployees.FirstOrDefault(s => s.EmployeeId == employeeId);
            if (employee != null)
            {
                ViewBag.EmployeeName = employee.FullName;
                ViewBag.EmployeeIMG = employee.Img;
            }

            var branch = _context.TblBranches.FirstOrDefault(s => s.BranchId == branchId);
            if (branch != null)
                ViewBag.BranchName = branch.BranchName;

            var table = _context.TblTables.FirstOrDefault(s => s.TableId == tableId);
            if (table != null)
                ViewBag.TableName = table.TableName;

            ViewBag.TableID = tableId;

            var menuItems = _context.TblMenuItems.ToList();
            ViewBag.Order_MenuItemAll = menuItems;
            ViewBag.Order_MenuItem = new SelectList(menuItems, "MenuItemId", "ItemName");
            
            var categories = _context.TblCategories
                .Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.CategoryName
                }).ToList();
            ViewBag.Order_Categories = new SelectList(categories, "Value", "Text");
            LayDL();
        }

        [HttpGet]
        public IActionResult EmployeeOrder(int TableID, int EmployeeID , int BranchID)
        {
            if (!_context.TblTables.Any(t => t.TableId == TableID))
            {
                return NotFound("Table not found.");
            }

            ViewBag.TableID = TableID;
            SetDefault(TableID, EmployeeID, BranchID);

            if (TempData["AlertMessage"] != null)
            {
                ViewBag.AlertMessage = TempData["AlertMessage"];
            }

            var model = new TblEmployeeOrder
            {
                TableId = TableID,
                EmployeeId = EmployeeID, 
                BranchId = BranchID  
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EmployeeOrder(int TableID, int EmployeeID, int BranchID, List<TblEmployeeOrderDetail> details, List<TblInvoice> invoices)
        {

            if (!details.Any() || details.All(d => d.MenuItemId == 0 || d.Quantity <= 0))
            {
                ModelState.AddModelError("", "Vui lòng thêm ít nhất một món hợp lệ.");
                LayDL();
                ViewBag.TableID = TableID;
                return View(new TblEmployeeOrder { TableId = TableID, EmployeeId = EmployeeID, BranchId = BranchID });
            }

            if (!invoices.Any() || invoices.Any(i => i.TotalAmount < 0 || i.DiscountAmount < 0 || i.FinalAmount < 0 || i.FinalAmount != i.TotalAmount - i.DiscountAmount))
            {
                ModelState.AddModelError("", "Hóa đơn không hợp lệ. Vui lòng kiểm tra lại tổng tiền, chiết khấu và số tiền cuối cùng.");
                LayDL();
                ViewBag.TableID = TableID;
                return View(new TblEmployeeOrder { TableId = TableID, EmployeeId = EmployeeID, BranchId = BranchID });
            }

            if (!_context.TblEmployees.Any(e => e.EmployeeId == EmployeeID) ||
                !_context.TblTables.Any(t => t.TableId == TableID) ||
                !_context.TblBranches.Any(b => b.BranchId == BranchID))
            {
                ModelState.AddModelError("", "Nhân viên, bàn hoặc chi nhánh không hợp lệ.");
                LayDL();
                ViewBag.TableID = TableID;
                ViewBag.EmployeeName = _context.TblEmployees.Find(EmployeeID)?.FullName;
                ViewBag.BranchName = _context.TblBranches.Find(BranchID)?.BranchName;
                ViewBag.TableName = _context.TblTables.Find(TableID)?.TableName;
                return View(new TblEmployeeOrder { TableId = TableID, EmployeeId = EmployeeID, BranchId = BranchID });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var newOrder = new TblEmployeeOrder
                {
                    TableId = TableID,
                    EmployeeId = EmployeeID,
                    BranchId = BranchID,
                    OrderTime = DateTime.Now
                };
                await _context.TblEmployeeOrders.AddAsync(newOrder);
                await _context.SaveChangesAsync();

                if (newOrder.OrderId <= 0)
                {
                    throw new Exception("Không thể tạo OrderID cho đơn hàng.");
                }

                var validDetails = details.Where(d => _context.TblMenuItems.Any(m => m.MenuItemId == d.MenuItemId) && d.Quantity > 0).ToList();
                if (!validDetails.Any())
                {
                    await transaction.RollbackAsync();
                    ModelState.AddModelError("", "Không có chi tiết đơn hàng hợp lệ.");
                    LayDL();
                    ViewBag.TableID = TableID;
                    return View(new TblEmployeeOrder { TableId = TableID, EmployeeId = EmployeeID, BranchId = BranchID });
                }

                foreach (var detail in validDetails)
                {
                    var newDetail = new TblEmployeeOrderDetail
                    {
                        OrderId = newOrder.OrderId,
                        MenuItemId = detail.MenuItemId,
                        Quantity = detail.Quantity,
                        Notes = detail.Notes
                    };
                    await _context.TblEmployeeOrderDetails.AddAsync(newDetail);
                }

                foreach (var invoice in invoices)
                {
                    var newInvoice = new TblInvoice
                    {
                        OrderId = newOrder.OrderId,
                        TotalAmount = invoice.TotalAmount,
                        DiscountAmount = invoice.DiscountAmount,
                        FinalAmount = invoice.FinalAmount,
                        Status = invoice.Status
                    };
                    await _context.TblInvoices.AddAsync(newInvoice);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                SetDefault(TableID, EmployeeID, BranchID);
                TempData["AlertMessage"] = "Thêm đơn hàng và hóa đơn thành công!";
                return RedirectToAction("ChooseTable");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", $"Lỗi khi lưu đơn hàng: {ex.Message}");
                if (ex.InnerException != null)
                {
                    ModelState.AddModelError("", $"Chi tiết lỗi: {ex.InnerException.Message}");
                }
                LayDL();
                ViewBag.EmployeeName = _context.TblEmployees.FirstOrDefault(s => s.EmployeeId == EmployeeID)?.FullName;
                ViewBag.BranchName = _context.TblBranches.FirstOrDefault(s => s.BranchId == BranchID)?.BranchName;
                ViewBag.TableName = _context.TblTables.FirstOrDefault(s => s.TableId == TableID)?.TableName;
                return View(new TblEmployeeOrder { TableId = TableID, EmployeeId = EmployeeID, BranchId = BranchID });
            }
        }


        public IActionResult List()
        {
            return Content("Order created successfully!");
        }
    }
}