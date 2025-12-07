using ShopElectronic.Models;
using ShopElectronic.Models.EntityFramework;
using System;
using System.Data.Entity;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ShopElectronic.Areas.admin.Controllers
{
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext dbContext = new ApplicationDbContext();

        // GET: admin/Menu
        public async Task<ActionResult> Index()
        {
            var items = await dbContext.Menus.ToListAsync();
            return View(items);
        }

        // GET: admin/Menu/Add
        // GET: admin/Menu/Add
        public ActionResult Add()
        {
            var model = new Menu(); // Khởi tạo đối tượng Menu mới
            return View(model);
        }

        // POST: admin/Menu/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Add(Menu model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.CreateDate = DateTime.Now;
                    model.ModifierDate = DateTime.Now;
                    model.Alias = ShopElectronic.Models.Common.FomatPath.FilterChar(model.Title);

                    dbContext.Menus.Add(model);
                    await dbContext.SaveChangesAsync();

                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi thêm mới menu: " + ex.Message);
                }
            }
            return View(model);
        }

        // GET: admin/Menu/Edit/{id}
        public async Task<ActionResult> Edit(int id)
        {
            var item = await dbContext.Menus.FindAsync(id);
            if (item == null)
            {
                return HttpNotFound();
            }
            return View(item);
        }

        // POST: admin/Menu/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Menu model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.ModifierDate = DateTime.Now;
                    model.Alias = ShopElectronic.Models.Common.FomatPath.FilterChar(model.Title);

                    dbContext.Menus.Attach(model);
                    dbContext.Entry(model).Property(x => x.Title).IsModified = true;
                    dbContext.Entry(model).Property(x => x.Description).IsModified = true;
                    dbContext.Entry(model).Property(x => x.Alias).IsModified = true;
                    dbContext.Entry(model).Property(x => x.Link).IsModified = true;
                    dbContext.Entry(model).Property(x => x.SeoTitle).IsModified = true;
                    dbContext.Entry(model).Property(x => x.SeoDescription).IsModified = true;
                    dbContext.Entry(model).Property(x => x.SeoKeywords).IsModified = true;
                    dbContext.Entry(model).Property(x => x.Position).IsModified = true;
                    dbContext.Entry(model).Property(x => x.ModifierDate).IsModified = true;

                    await dbContext.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi cập nhật menu: " + ex.Message);
                }
            }
            return View(model);
        }

        // POST: admin/Menu/Delete
        [HttpPost]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var item = await dbContext.Menus.FindAsync(id);
                if (item == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy mục menu" });
                }

                dbContext.Menus.Remove(item);
                await dbContext.SaveChangesAsync();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi khi xóa menu: " + ex.Message });
            }
        }

        // POST: admin/Menu/IsActive
        [HttpPost]
        public async Task<ActionResult> IsActive(int id)
        {
            try
            {
                var item = await dbContext.Menus.FindAsync(id);
                if (item == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy mục menu" });
                }

                item.IsActive = !item.IsActive;
                dbContext.Entry(item).State = EntityState.Modified;
                await dbContext.SaveChangesAsync();

                return Json(new { success = true, isActive = item.IsActive });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi khi cập nhật trạng thái: " + ex.Message });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                dbContext.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
