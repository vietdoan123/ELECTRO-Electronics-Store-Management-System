using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ShopElectronic.Models
{
    public class OrderInfoViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên.")]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Địa chỉ giao hàng không được để trống.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập email.")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Bạn phải đồng ý với các điều khoản")]
        public bool TermsAccepted { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán.")]
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn phương thức thanh toán.")]
        public int Payment { get; set; }

        public int PaymentVN { get; set; }
    }
}
