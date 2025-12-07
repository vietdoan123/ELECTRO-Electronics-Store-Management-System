using Microsoft.Ajax.Utilities;
using ShopElectronic.Models;
using ShopElectronic.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShopElectronic.Controllers
{
    public class MenuController : Controller
    {
        private ShopElectronicDBEntities dbContext = new ShopElectronicDBEntities();

        // GET: Menu
        public ActionResult Index()
        {
            return View();
        }
        // Main menu 
        public ActionResult getMenu()
        {
            // Get menu - order by position
            var menuItems = dbContext.Menus.OrderBy(x => x.Position).ToList();
            return PartialView(menuItems.ToList());
        }
        public ActionResult MenuLeft(int? id)
        {
            if (id != null)
            {
                ViewBag.CateId = id;
            }
            // Get menu - order by position
            var menuItems = dbContext.ProductCategories.OrderBy(x => x.Id).ToList();
            return PartialView("MenuLeft", menuItems);
        }

        // Menu Product Category
        public ActionResult MenuProductCategory()
        {
            var itemsPC = dbContext.ProductCategories.ToList();
            return PartialView("MenuProductCategory", itemsPC);
        }
        // Menu Product New Category
        public ActionResult MenuNewProdCate()
        {
            var itemsPC = dbContext.ProductCategories.ToList();
            return PartialView("MenuNewProdCate", itemsPC);
        }
        // Menu Product Sale Category
        public ActionResult MenuSaleProdCate()
        {
            var itemsPC = dbContext.ProductCategories.ToList();
            return PartialView("MenuSaleProdCate", itemsPC);
        }
    }
}