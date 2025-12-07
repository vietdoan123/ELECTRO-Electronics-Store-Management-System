using ShopElectronic.Models;
using ShopElectronic.Models.EntityFramework;
using PagedList;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShopElectronic.Areas.admin.Controllers
{
    public class ProductsController : Controller
    {
        private ApplicationDbContext dbContext = new ApplicationDbContext();

        // GET: admin/Products
        public ActionResult Index(int? page)
        {
            var pageSize = 10;
            var pageIndex = page ?? 1;

            var items = dbContext.Products.OrderByDescending(x => x.Id).ToPagedList(pageIndex, pageSize);
            ViewBag.PageSize = pageSize;
            ViewBag.Page = page;

            return View(items);
        }

        // GET: admin/Products/Add
        public ActionResult Add()
        {
            ViewBag.ProductCategory = new SelectList(dbContext.ProductCategories.ToList(), "Id", "Title");
            return View();
        }

        // POST: admin/Products/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)] // Cho phép HTML trong nội dung
        public ActionResult Add(Product model, List<string> Images, int rDefault)
        {
            if (ModelState.IsValid)
            {
                model.CreateDate = DateTime.Now;
                model.ModifierDate = DateTime.Now;
                model.SeoTitle = string.IsNullOrEmpty(model.SeoTitle) ? model.Name : model.SeoTitle;
                model.Alias = string.IsNullOrEmpty(model.Alias) ? ShopElectronic.Models.Common.FomatPath.FilterChar(model.Name) : model.Alias;

                dbContext.Products.Add(model);
                dbContext.SaveChanges();

                if (Images != null && Images.Count > 0)
                {
                    for (int i = 0; i < Images.Count; i++)
                    {
                        dbContext.ProductImages.Add(new ProductImage
                        {
                            ProductID = model.Id,
                            Image = Images[i],
                            IsDefault = (i + 1 == rDefault)
                        });
                    }
                    dbContext.SaveChanges();
                }

                return RedirectToAction("Index");
            }

            ViewBag.ProductCategory = new SelectList(dbContext.ProductCategories.ToList(), "Id", "Title");
            return View(model);
        }

        [HttpPost]
        public ActionResult UploadImages(HttpPostedFileBase img)
        {
            if (img != null && img.ContentLength > 0)
            {
                var directory = Server.MapPath("~/Uploads/images");
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var fileName = Path.GetFileName(img.FileName);
                var path = Path.Combine(directory, fileName);
                img.SaveAs(path);

                return Json(new { success = true, imageUrl = "/Uploads/images/" + fileName });
            }

            return Json(new { success = false });
        }

        // GET: admin/Products/Edit/id
        public ActionResult Edit(int id)
        {
            ViewBag.ProductCategoryList = new SelectList(dbContext.ProductCategories.ToList(), "Id", "Title");
            var item = dbContext.Products.Find(id);
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product model)
        {
            if (ModelState.IsValid)
            {
                model.ModifierDate = DateTime.Now;
                model.Alias = ShopElectronic.Models.Common.FomatPath.FilterChar(model.Name);
                dbContext.Products.Attach(model);
                dbContext.Entry(model).State = System.Data.Entity.EntityState.Modified;
                dbContext.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.ProductCategoryList = new SelectList(dbContext.ProductCategories.ToList(), "Id", "Title");
            return View(model);
        }

        // POST: admin/Products/Delete
        [HttpPost]
        public ActionResult Delete(int id)
        {
            var item = dbContext.Products.Find(id);
            if (item != null)
            {
                var checkImg = item.ProductImages.Where(x => x.ProductID == item.Id).ToList();
                if (checkImg.Any())
                {
                    foreach (var img in checkImg)
                    {
                        var filePath = Server.MapPath(img.Image);
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                    }
                    dbContext.ProductImages.RemoveRange(checkImg);
                }

                dbContext.Products.Remove(item);
                dbContext.SaveChanges();
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        // POST: admin/Products/IsActive
        [HttpPost]
        public ActionResult IsActive(int id)
        {
            var item = dbContext.Products.Find(id);
            if (item != null)
            {
                item.IsActive = !item.IsActive;
                dbContext.Entry(item).State = System.Data.Entity.EntityState.Modified;
                dbContext.SaveChanges();
                return Json(new { success = true, isActive = item.IsActive });
            }

            return Json(new { success = false });
        }

        // POST: admin/Products/IsHome
        [HttpPost]
        public ActionResult IsHome(int id)
        {
            var item = dbContext.Products.Find(id);
            if (item != null)
            {
                item.IsHome = !item.IsHome;
                dbContext.Entry(item).State = System.Data.Entity.EntityState.Modified;
                dbContext.SaveChanges();
                return Json(new { success = true, isHome = item.IsHome });
            }

            return Json(new { success = false });
        }

        // POST: admin/Products/IsSale
        [HttpPost]
        public ActionResult IsSale(int id)
        {
            var item = dbContext.Products.Find(id);
            if (item != null)
            {
                item.IsSale = !item.IsSale;
                dbContext.Entry(item).State = System.Data.Entity.EntityState.Modified;
                dbContext.SaveChanges();
                return Json(new { success = true, isSale = item.IsSale });
            }

            return Json(new { success = false });
        }

        // POST: admin/Products/DeleteAll
        [HttpPost]
        public ActionResult DeleteAll(string ids)
        {
            if (!string.IsNullOrEmpty(ids))
            {
                var items = ids.Split(',');
                foreach (var id in items)
                {
                    var item = dbContext.Products.Find(Convert.ToInt32(id));
                    if (item != null)
                    {
                        var checkImg = item.ProductImages.Where(x => x.ProductID == item.Id).ToList();
                        if (checkImg.Any())
                        {
                            foreach (var img in checkImg)
                            {
                                var filePath = Server.MapPath(img.Image);
                                if (System.IO.File.Exists(filePath))
                                {
                                    System.IO.File.Delete(filePath);
                                }
                            }
                            dbContext.ProductImages.RemoveRange(checkImg);
                        }
                        dbContext.Products.Remove(item);
                    }
                }
                dbContext.SaveChanges();
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }
    }
}
