using GiapDepTrai.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.Globalization;

namespace GiapDepTrai.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class tblMenuItemController : Controller
    {
        private readonly QlChuoiNhaHang1Context _context;
        public tblMenuItemController(QlChuoiNhaHang1Context context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Add()
        {
            LayDL();
            return View();
        }
        public void LayDL()
        {
            var employee = _context.TblBranches
                .Select(t => new SelectListItem
                {
                    Value = t.BranchId.ToString(),
                    Text = t.BranchName
                }).ToList();
            var category = _context.TblCategories
                .Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.CategoryName
                }).ToList();

            ViewBag.MenuItem_Branch = new SelectList(employee, "Value", "Text");
            ViewBag.MenuItem_Category = new SelectList(category, "Value", "Text");
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddNewMenuItem menu)
        {

            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    TempData["ErrorMessage"] = error.ErrorMessage;
                }
                return View(menu);
            }
            var item = new TblMenuItem
            { 
                ItemName = menu.ItemName,
                Descriptions = menu.Descriptions,
                Price = menu.Price,
                CategoryId = menu.CategoryId,
                ImageUrl = menu.ImageUrl,
                IsAvailable = menu.IsAvailable,
                BranchId = menu.BranchId
            };
            await _context.TblMenuItems.AddAsync(item);
            await _context.SaveChangesAsync();
            LayDL();
            return RedirectToAction("List", new { page = 1 });
        }
        [HttpGet]
        public async Task<IActionResult> List(string? searchMenuItem, int page = 1, int pageSize = 5)
        {
            LayDL();
            var query = _context.TblMenuItems.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchMenuItem))
            {
                bool isNumeric = decimal.TryParse(searchMenuItem, out decimal searchNumber);

                query = query.Where(s =>
                    (!string.IsNullOrEmpty(s.ItemName) && s.ItemName.Contains(searchMenuItem)) ||
                    (s.BranchId.HasValue && s.BranchId.Value.ToString().Contains(searchMenuItem)) ||

                    (s.CategoryId.HasValue && s.CategoryId.Value.ToString().Contains(searchMenuItem)) ||
                    (s.Price.HasValue && (
                        (isNumeric && s.Price.Value == searchNumber) ||
                        (!isNumeric && s.Price.Value.ToString(CultureInfo.InvariantCulture).Contains(searchMenuItem))
                    ))
                );
            }
            int totalItems = await query.CountAsync();
            var branch = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPagesMenuItem = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.CurrentPageMenuItem = page;

            return View(branch);
        }
        [HttpGet]
        public async Task<IActionResult>Edit(int id)
        {
            var item = await _context.TblMenuItems.FindAsync(id);
            LayDL();
            return View(item);
        }
        [HttpPost]
        public async Task<IActionResult>Edit(TblMenuItem menu)
        {

            var item = await _context.TblMenuItems.FindAsync(menu.MenuItemId);
            if(item is not null)
            {
                item.MenuItemId = menu.MenuItemId;
                item.ItemName = menu.ItemName;
                item.Descriptions = menu.Descriptions;
                item.CategoryId = menu.CategoryId;
                item.Price = menu.Price;
                item.ImageUrl = menu.ImageUrl;
                item.IsAvailable = menu.IsAvailable;
                item.BranchId = menu.BranchId;
                await _context.SaveChangesAsync();
            }
            LayDL();
            return RedirectToAction("List", new { page = 1 });
        }
        [HttpPost]
        public async Task<IActionResult> Delete(TblMenuItem menu)
        {
            try
            {
                var item = await _context.TblMenuItems.AsNoTracking().FirstOrDefaultAsync(s => s.MenuItemId == menu.MenuItemId);
                if (item is not null)
                {
                    _context.TblMenuItems.Remove(item);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Xóa thành công!";
                }
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "Không thể xóa. Dữ liệu đang được sử dụng.";

            }
            return RedirectToAction("List");
        }
        public async Task<IActionResult> ExportExcel()
        {
            try
            {
                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                List<TblMenuItem> list;
                using (var context = new QlChuoiNhaHang1Context())
                {
                    list = await context.TblMenuItems.ToListAsync();
                }

                var curentdate = DateTime.Now.ToString("yyyyMMdd_HHmmss");


                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("tblMenuItem");

                    worksheet.Cells["A1"].Value = "Mã món";
                    worksheet.Cells["B1"].Value = "Tên món";
                    worksheet.Cells["C1"].Value = "Mô tả";
                    worksheet.Cells["D1"].Value = "Gía";
                    worksheet.Cells["E1"].Value = "Mã danh mục";
                    worksheet.Cells["F1"].Value = "Ảnh";
                    worksheet.Cells["G1"].Value = "Trạng thái";
                    worksheet.Cells["H1"].Value = "Mã chi nhánh";

                    for (int i = 0; i < list.Count; i++)
                    {
                        worksheet.Cells[i + 2, 1].Value = list[i].MenuItemId;
                        worksheet.Cells[i + 2, 2].Value = list[i].ItemName;
                        worksheet.Cells[i + 2, 3].Value = list[i].Descriptions;
                        worksheet.Cells[i + 2, 4].Value = list[i].Price;
                        worksheet.Cells[i + 2, 5].Value = list[i].CategoryId;
                        worksheet.Cells[i + 2, 6].Value = list[i].ImageUrl;
                        worksheet.Cells[i + 2, 7].Value = list[i].IsAvailable;
                        worksheet.Cells[i + 2, 8].Value = list[i].BranchId;

                    }

                    worksheet.Cells.AutoFitColumns();

                    var stream = new MemoryStream(await package.GetAsByteArrayAsync());
                    stream.Position = 0;
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"TblEmployee{curentdate}.xlsx");
                }

            }
            catch (Exception ex)
            {
                return BadRequest($"Lỗi: {ex.Message}");
            }

        }
    }

}
