namespace DoAnLTW_WebQuanLyTourDuLich.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class User_tour
    {
        [Key]
        [StringLength(10)]
        public string ID_user { get; set; }

        [StringLength(20)]
        public string Username { get; set; }

        [StringLength(20)]
        public string Pass_word { get; set; }

        [StringLength(20)]
        public string Full_name { get; set; }

        [StringLength(20)]
        public string Email { get; set; }

        public int? Phone { get; set; }
    }
}
