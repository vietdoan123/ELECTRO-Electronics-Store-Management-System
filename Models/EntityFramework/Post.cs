namespace ShopElectronic.Models.EntityFramework
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    using System.Web.Mvc;

    [Table("Post")]
    public partial class Post
    {
        public int Id { get; set; }

        public int MenuID { get; set; }

        public string Description { get; set; }
        [AllowHtml]
        public string Detail { get; set; }

        public string Image { get; set; }

        public string SeoTitle { get; set; }

        public string SeoDescription { get; set; }

        public string SeoKeywords { get; set; }

        public DateTime CreateDate { get; set; }

        public DateTime ModifierDate { get; set; }

        public string Alias { get; set; }

        public bool IsActive { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; }

        public virtual Menu Menu { get; set; }
    }
}
