namespace DoAnLTW_WebQuanLyTourDuLich.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("User_tour")]
    public partial class User_tour
    {
        [Key]
        [StringLength(10)]
        [Column(TypeName = "varchar")]  // SQL: VARCHAR(10)
        public string ID_user { get; set; }

        [StringLength(50)]
        [Column(TypeName = "nvarchar")]  // SQL: NVARCHAR(50)
        public string Username { get; set; }

        [StringLength(255)]
        [Column(TypeName = "nvarchar")]  // SQL: NVARCHAR(255)
        public string Pass_word { get; set; }

        [StringLength(50)]
        [Column(TypeName = "nvarchar")]  // SQL: NVARCHAR(50)
        public string Full_name { get; set; }

        [StringLength(100)]
        [Column(TypeName = "nvarchar")]  // SQL: NVARCHAR(100)
        public string Email { get; set; }

        public int? Phone { get; set; }  // SQL: int (cho phép NULL)
    }
}
