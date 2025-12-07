using ShopElectronic.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShopElectronic.Controllers
{
    public class PostController : Controller
    {
        private ShopElectronicDBEntities dbContext = new ShopElectronicDBEntities();

        // GET: Post
        public ActionResult Index(int? page)
        {
            int pageSize = 6;
            int currentPage = page ?? 1;

            var posts = dbContext.Posts
                                .Where(p => p.IsActive)
                                .OrderByDescending(p => p.CreateDate)
                                .Skip((currentPage - 1) * pageSize)
                                .Take(pageSize)
                                .ToList();

            var totalPosts = dbContext.Posts.Count(p => p.IsActive);
            var totalPages = (int)Math.Ceiling((double)totalPosts / pageSize);

            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentPage = currentPage;

            return View(posts);
        }

        // Action to show post detail
        [HttpGet]
        public ActionResult Detail(int id)
        {
            var post = dbContext.Posts.FirstOrDefault(p => p.Id == id);
            if (post == null)
            {
                return HttpNotFound();
            }

            return View(post);
        }

        // Action to add new post
        [HttpGet]
        public ActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Add(Post post, HttpPostedFileBase img)
        {
            if (ModelState.IsValid)
            {
                if (img != null && img.ContentLength > 0)
                {
                    // Lưu ảnh vào thư mục
                    var fileName = System.IO.Path.GetFileName(img.FileName);
                    var path = System.IO.Path.Combine(Server.MapPath("~/Content/Images"), fileName);
                    img.SaveAs(path);

                    // Lưu đường dẫn ảnh vào database
                    post.Image = "/Content/Images/" + fileName;
                }

                post.CreateDate = DateTime.Now;
                dbContext.Posts.Add(post);
                dbContext.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(post);
        }
    }
}
