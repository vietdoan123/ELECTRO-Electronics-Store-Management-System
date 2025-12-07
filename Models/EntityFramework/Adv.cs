namespace ShopElectronic.Models.EntityFramework
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Adv")]
    public partial class Adv
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(500)]
        public string Image { get; set; }

        public int Type { get; set; }

        public string Link { get; set; }

        public DateTime CreateDate { get; set; }

        public DateTime ModifierDate { get; set; }

        public string Alias { get; set; }
    }
}
