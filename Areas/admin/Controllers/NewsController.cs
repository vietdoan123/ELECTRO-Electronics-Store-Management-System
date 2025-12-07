using ShopElectronic.Models;
using ShopElectronic.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;

namespace ShopElectronic.Areas.admin.Controllers
{
    public class NewsController : Controller
    {
        private ApplicationDbContext dbContext = new ApplicationDbContext();

        // GET: admin/News
        public ActionResult Index(string search, int? page)
        {
            // the number of news per 1 page
            var pageSize = 10;
            if (page == null)
            {
                page = 1;
            }
            IEnumerable<News> items = dbContext.News.OrderByDescending(x => x.Id);
            if (!string.IsNullOrEmpty(search))
            {
                items = items.Where(x => x.Alias.Contains(search) || x.Title.Contains(search));
            }
            var pageIndex = page.HasValue ? Convert.ToInt32(page) : 1;
            items = items.ToPagedList(pageIndex, pageSize);
            ViewBag.PageSize = pageSize;
            ViewBag.Page = page;
            return View(items);
        }

        // GET: admin/News/Add
        public ActionResult Add()
        {
            return View();
        }

        // POST: admin/News/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(News model, HttpPostedFileBase img)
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
                    model.Image = "/Uploads/images/" + fileName;
                }

                model.CreateDate = DateTime.Now;
                model.ModifierDate = DateTime.Now;
                model.MenuID = 6;
                model.Alias = ShopElectronic.Models.Common.FomatPath.FilterChar(model.Title);
                dbContext.News.Add(model);
                dbContext.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // GET: admin/News/Edit/id
        public ActionResult Edit(int id)
        {
            var item = dbContext.News.Find(id);
            return View(item);
        }

        // POST: admin/News/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(News model, HttpPostedFileBase img)
        {
            if (ModelState.IsValid)
            {
                var existingEntity = dbContext.News.Find(model.Id);
                if (existingEntity != null)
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
                        existingEntity.Image = "/Uploads/images/" + fileName;
                    }

                    // Cập nhật các trường khác
                    existingEntity.Title = model.Title;
                    existingEntity.Description = model.Description;
                    existingEntity.Detail = model.Detail;
                    existingEntity.SeoTitle = model.SeoTitle;
                    existingEntity.SeoDescription = model.SeoDescription;
                    existingEntity.SeoKeywords = model.SeoKeywords;
                    existingEntity.IsActive = model.IsActive;
                    existingEntity.ModifierDate = DateTime.Now;
                    existingEntity.Alias = ShopElectronic.Models.Common.FomatPath.FilterChar(model.Title);

                    dbContext.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            return View(model);
        }

        // POST: admin/News/Delete
        [HttpPost]
        public ActionResult Delete(int id)
        {
            var item = dbContext.News.Find(id);
            if (item != null)
            {
                dbContext.News.Remove(item);
                dbContext.SaveChanges();
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        // POST: admin/News/IsActive
        [HttpPost]
        public ActionResult IsActive(int id)
        {
            var item = dbContext.News.Find(id);
            if (item != null)
            {
                item.IsActive = !item.IsActive;
                dbContext.Entry(item).State = System.Data.Entity.EntityState.Modified;
                dbContext.SaveChanges();
                return Json(new { success = true, isActive = item.IsActive });
            }

            return Json(new { success = false });
        }

        // POST: admin/News/DeleteAll
        [HttpPost]
        public ActionResult DeleteAll(string ids)
        {
            if (!string.IsNullOrEmpty(ids))
            {
                var items = ids.Split(',').Select(id => Convert.ToInt32(id));
                foreach (var id in items)
                {
                    var item = dbContext.News.Find(id);
                    if (item != null)
                    {
                        dbContext.News.Remove(item);
                        dbContext.SaveChanges();
                    }
                }
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }
    }
}
