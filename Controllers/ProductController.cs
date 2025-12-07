using PagedList;
using ShopElectronic.Models;
using ShopElectronic.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure.MappingViews;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShopElectronic.Controllers
{
    public class ProductController : Controller
    {
        private ShopElectronicDBEntities dbContext = new ShopElectronicDBEntities();
        // GET: AllProducts - Products Page
        public ActionResult Index(int? page)
        {
            var pageSize = 6;
            if (page == null)
            {
                page = 1;
            }
            IEnumerable<Product> items = dbContext.Products.OrderByDescending(x => x.Id);
            var pageIndex = page.HasValue ? Convert.ToInt32(page) : 1;
            items = items.ToPagedList(pageIndex, pageSize);
            ViewBag.PageSize = pageSize;
            ViewBag.Page = page;
            return View(items);
        }
        // GET: 1 Product - Product Detail Page
        public ActionResult ProductDetail(string alias, int id)
        {
            var item = dbContext.Products.Find(id);

            return View(item);
        }


        //GET Products By Category - Products Page
        public ActionResult ProductsByCategory(string alias, int id, int? page)
        {
            var pageSize = 6;
            if (page == null)
            {
                page = 1;
            }
            IEnumerable<Product> items = dbContext.Products.Where(x => x.ProductCategoryID == id).ToList();
            var pageIndex = page.HasValue ? Convert.ToInt32(page) : 1;
            items = items.ToPagedList(pageIndex, pageSize);
            ViewBag.PageSize = pageSize;
            ViewBag.Page = page;

            var cate = dbContext.ProductCategories.Find(id);
            if (cate != null)
            {
                ViewBag.CateName = cate.Title;
            }
            ViewBag.CateId = id;
            return View(items);
        }

        // GET News Products by Category Alias - Home Page
        public ActionResult ProductItemsByCateID(string alias)
        {
            var listProducts = dbContext.Products.Where(x => x.ProductCategory.Alias == alias && x.IsHome && x.IsActive).Take(10).ToList();
            return PartialView(listProducts);
        }

        // GET Sale Products by Category Alias - Home Page
        public ActionResult ProductItemsSaleByCateID(string alias)
        {
            var listProducts = dbContext.Products.Where(x => x.ProductCategory.Alias == alias && x.IsSale && x.IsActive).Take(10).ToList();
            return PartialView(listProducts);
        }

        // GET All Sale Products by Category Alias - Home Page
        public ActionResult AllProductItemsSale(int top)
        {
            var listProducts = dbContext.Products.Where(x => x.IsSale && x.IsActive).OrderBy(e => e.Id).Skip(top).Take(3).ToList();
            return PartialView(listProducts);
        }
        public ActionResult Search(string query, int category = 0, int? page = 1)
        {
            var pageSize = 6;
            var products = dbContext.Products.Where(p =>
                (category == 0 || p.ProductCategoryID == category) &&
                (string.IsNullOrEmpty(query) || p.Name.Contains(query))
            ).ToList();

            var pageIndex = page.HasValue ? Convert.ToInt32(page) : 1;
            var pagedProducts = products.ToPagedList(pageIndex, pageSize);

            ViewBag.Query = query;
            ViewBag.Category = category;

            return View(pagedProducts); // Hiển thị kết quả tìm kiếm đã phân trang
        }
    }
}