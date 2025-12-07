using ShopElectronic.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShopElectronic.Controllers
{
    public class NewsController : Controller
    {
        private ShopElectronicDBEntities dbContext = new ShopElectronicDBEntities();

        // GET: News
        public ActionResult Index(int? page)
        {
            int pageSize = 6;
            int currentPage = page ?? 1;

            var news = dbContext.News
                .Where(n => n.IsActive)
                .OrderByDescending(n => n.CreateDate)
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var totalPosts = dbContext.News.Count(n => n.IsActive);
            var totalPages = (int)Math.Ceiling((double)totalPosts / pageSize);

            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentPage = currentPage;

            ViewBag.LatestNews = GetLatestNews();
            ViewBag.FeaturedNews = GetFeaturedNews();

            return View(news);
        }

        // Action to display the detail of a single post
        public ActionResult Detail(int id)
        {
            var post = dbContext.News.FirstOrDefault(n => n.Id == id);
            if (post == null)
            {
                return HttpNotFound();
            }

            ViewBag.RelatedNews = GetRelatedNews(post);

            return View(post);
        }

        // Get the latest news
        private List<News> GetLatestNews()
        {
            return dbContext.News
                .Where(n => n.IsActive)
                .OrderByDescending(n => n.CreateDate)
                .Take(5)
                .ToList();
        }

        // Get the featured news
        private List<News> GetFeaturedNews()
        {
            // Assuming that you have a way to determine featured news,
            // e.g., using a specific category ID or any other logic
            return dbContext.News
                .Where(n => n.IsActive)
                .OrderByDescending(n => n.CreateDate)
                .Take(5)
                .ToList();
        }

        // Get related news based on the current post's MenuID
        private List<News> GetRelatedNews(News currentNews)
        {
            return dbContext.News
                .Where(n => n.IsActive && n.MenuID == currentNews.MenuID && n.Id != currentNews.Id)
                .OrderByDescending(n => n.CreateDate)
                .Take(5)
                .ToList();
        }
    }
}
