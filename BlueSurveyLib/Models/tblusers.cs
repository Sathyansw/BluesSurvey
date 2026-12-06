using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlueSurveyLib.Models
{
    [Table("tblusers")]
    public class TblUsers
    {
        public int? userid { get; set; }
        public int? accountpassword { get; set; }

        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? email { get; set; }
    }
}
