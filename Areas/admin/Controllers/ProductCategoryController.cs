using ShopElectronic.Models.EntityFramework;
using ShopElectronic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShopElectronic.Areas.admin.Controllers
{
    public class ProductCategoryController : Controller
    {
        private ApplicationDbContext dbContext = new ApplicationDbContext();

        // GET: admin/ProductCategory
        public ActionResult Index()
        {
            var items = dbContext.ProductCategories.ToList();
            return View(items);
        }

        // GET: admin/ProductCategory/Add
        public ActionResult Add()
        {
            return View();
        }

        // POST: admin/ProductCategory/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(ProductCategory model, HttpPostedFileBase img)
        {
            if (ModelState.IsValid)
            {
                if (img != null && img.ContentLength > 0)
                {
                    // Đảm bảo thư mục tồn tại
                    var directory = Server.MapPath("~/Uploads/images");
                    if (!System.IO.Directory.Exists(directory))
                    {
                        System.IO.Directory.CreateDirectory(directory);
                    }

                    // Lưu ảnh vào thư mục
                    var fileName = System.IO.Path.GetFileName(img.FileName);
                    var path = System.IO.Path.Combine(directory, fileName);
                    img.SaveAs(path);

                    // Lưu đường dẫn ảnh vào database
                    model.Banner = "/Uploads/images/" + fileName;
                }

                model.CreateDate = DateTime.Now;
                model.ModifierDate = DateTime.Now;
                model.Alias = ShopElectronic.Models.Common.FomatPath.FilterChar(model.Title);
                dbContext.ProductCategories.Add(model);
                dbContext.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // GET: admin/ProductCategory/Edit/id
        public ActionResult Edit(int id)
        {
            var item = dbContext.ProductCategories.Find(id);
            return View(item);
        }

        // POST: admin/ProductCategory/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductCategory model, HttpPostedFileBase img)
        {
            if (ModelState.IsValid)
            {
                if (img != null && img.ContentLength > 0)
                {
                    // Đảm bảo thư mục tồn tại
                    var directory = Server.MapPath("~/Uploads/images");
                    if (!System.IO.Directory.Exists(directory))
                    {
                        System.IO.Directory.CreateDirectory(directory);
                    }

                    // Lưu ảnh vào thư mục
                    var fileName = System.IO.Path.GetFileName(img.FileName);
                    var path = System.IO.Path.Combine(directory, fileName);
                    img.SaveAs(path);

                    // Lưu đường dẫn ảnh vào database
                    model.Banner = "/Uploads/images/" + fileName;
                }
                else
                {
                    // Giữ lại ảnh cũ nếu không có ảnh mới được tải lên
                    dbContext.Entry(model).Property(m => m.Banner).IsModified = false;
                }

                model.ModifierDate = DateTime.Now;
                model.Alias = ShopElectronic.Models.Common.FomatPath.FilterChar(model.Title);
                dbContext.ProductCategories.Attach(model);
                dbContext.Entry(model).State = System.Data.Entity.EntityState.Modified;
                dbContext.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // POST: admin/ProductCategory/Delete
        [HttpPost]
        public ActionResult Delete(int id)
        {
            var item = dbContext.ProductCategories.Find(id);
            if (item != null)
            {
                dbContext.ProductCategories.Remove(item);
                dbContext.SaveChanges();
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        // POST: admin/ProductCategory/DeleteAll
        [HttpPost]
        public ActionResult DeleteAll(string ids)
        {
            if (!string.IsNullOrEmpty(ids))
            {
                var items = ids.Split(',');
                foreach (var id in items)
                {
                    var item = dbContext.ProductCategories.Find(Convert.ToInt32(id));
                    if (item != null)
                    {
                        dbContext.ProductCategories.Remove(item);
                        dbContext.SaveChanges();
                    }
                }
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }
    }
}
