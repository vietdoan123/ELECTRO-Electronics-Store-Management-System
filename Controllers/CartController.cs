using ShopElectronic.Models;
using ShopElectronic.Models.Common;
using ShopElectronic.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ShopElectronic.Controllers
{
    public class CartController : Controller
    {
        private ApplicationDbContext dbContext = new ApplicationDbContext();

        public ActionResult Index()
        {
            var cart = (Cart)Session["Cart"];
            ViewBag.CheckCart = cart?.Items.Any() == true;
            return View();
        }

        public ActionResult ShowCountNum()
        {
            var cart = (Cart)Session["Cart"];
            return Json(new { Count = cart?.Items.Count ?? 0 }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddToCart(int id, int quantity)
        {
            var response = new { Success = false, Code = -1, Count = 0 };
            var product = dbContext.Products.FirstOrDefault(x => x.Id == id);

            if (product != null)
            {
                var cart = (Cart)Session["Cart"] ?? new Cart();
                var item = new CartItems
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    CategoryName = product.ProductCategory?.Title,
                    Alias = product.Alias,
                    Quantity = quantity,
                    ProductImg = product.ProductImages.FirstOrDefault(x => x.IsDefault)?.Image,
                    Price = product.PriceSale > 0 ? (decimal)product.PriceSale : product.Price,
                    TotalPrice = quantity * (product.PriceSale > 0 ? (decimal)product.PriceSale : product.Price)
                };

                cart.AddToCart(item, quantity);
                Session["Cart"] = cart;

                response = new { Success = true, Code = 1, Count = cart.Items.Count };
            }

            return Json(response);
        }

        public ActionResult Show_Cart_Items()
        {
            var cart = (Cart)Session["Cart"];
            var model = cart?.Items ?? new List<CartItems>();
            ViewBag.CheckCart = model.Any();
            return PartialView(model);
        }

        [HttpPost]
        public ActionResult UpdateQuantity(int id, int quantity)
        {
            var response = new { Success = false, Message = "Không thể cập nhật số lượng." };
            var cart = (Cart)Session["Cart"];

            if (cart != null && quantity > 0)
            {
                cart.UpdateQuantity(id, quantity); // Cập nhật số lượng trong giỏ hàng
                Session["Cart"] = cart; // Cập nhật lại session sau khi thay đổi số lượng
                response = new { Success = true, Message = "Số lượng đã được cập nhật." };
            }

            return Json(response);
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            var response = new { Success = false, Message = "Không thể xóa sản phẩm.", Empty = false }; // Đặt giá trị mặc định cho Empty
            var cart = (Cart)Session["Cart"];

            if (cart != null)
            {
                cart.Remove(id); // Phương thức để xóa sản phẩm khỏi giỏ hàng
                Session["Cart"] = cart; // Cập nhật lại session

                // Kiểm tra xem giỏ hàng có còn sản phẩm không
                if (cart.Items.Count == 0)
                {
                    response = new { Success = true, Message = "Giỏ hàng đã trống.", Empty = true };
                }
                else
                {
                    response = new { Success = true, Message = "Sản phẩm đã được xóa.", Empty = false };
                }
            }

            return Json(response);
        }



        [HttpPost]
        public ActionResult DeleteAll()
        {
            Session["Cart"] = null; // Xóa toàn bộ giỏ hàng
            return Json(new { Success = true });
        }

        public ActionResult CheckOut()
        {
            var cart = (Cart)Session["Cart"];
            ViewBag.CheckCart = cart?.Items.Any() == true;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CheckOut(OrderInfoViewModel model)
        {
            await Task.CompletedTask;
            return Json(new { success = true });
        }
        public ActionResult Show_Checkout_Items()
        {
            var cart = (Cart)Session["Cart"];
            return PartialView(cart?.Items ?? Enumerable.Empty<CartItems>());
        }
        public ActionResult CheckOutSuccess()
        {
            return View();
        }
    }
}
