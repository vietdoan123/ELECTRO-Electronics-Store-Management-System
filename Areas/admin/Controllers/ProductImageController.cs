using ShopElectronic.Models;
using ShopElectronic.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShopElectronic.Areas.admin.Controllers
{
    public class ProductImageController : Controller
    {
        private ApplicationDbContext dbContext = new ApplicationDbContext();

        // GET: admin/ProductImage
        public ActionResult Index(int id)
        {
            ViewBag.ProductID = id;
            var items = dbContext.ProductImages.Where(x => x.ProductID == id).ToList();
            return View(items);
        }

        [HttpPost]
        public ActionResult AddImage(int productId, HttpPostedFileBase img)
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

                dbContext.ProductImages.Add(new ProductImage
                {
                    ProductID = productId,
                    Image = "/Uploads/images/" + fileName,
                    IsDefault = false
                });
                dbContext.SaveChanges();
                return Json(new { Success = true });
            }
            return Json(new { Success = false });
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            var item = dbContext.ProductImages.Find(id);
            if (item != null)
            {
                var filePath = Server.MapPath(item.Image);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                dbContext.ProductImages.Remove(item);
                dbContext.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        [HttpPost]
        public ActionResult DeleteAll(int productId)
        {
            var items = dbContext.ProductImages.Where(x => x.ProductID == productId).ToList();
            if (items.Any())
            {
                foreach (var item in items)
                {
                    var filePath = Server.MapPath(item.Image);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                dbContext.ProductImages.RemoveRange(items);
                dbContext.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        [HttpPost]
        public ActionResult DefaultImage(int id)
        {
            var item = dbContext.ProductImages.Find(id);
            if (item != null)
            {
                var productID = item.ProductID;
                var oldDefault = dbContext.ProductImages.Where(e => e.ProductID == productID && e.IsDefault == true).ToList();

                oldDefault.ForEach(e => e.IsDefault = false);
                item.IsDefault = true;
                dbContext.Entry(item).State = System.Data.Entity.EntityState.Modified;
                dbContext.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }
    }
}
