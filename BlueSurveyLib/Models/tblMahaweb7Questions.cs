using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlueSurveyLib.Models
{
    [Table("tblMahaweb7Questions")]
    public class tblMahaweb7Questions
    {
        public bool? qid { get; set; }

        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? qtext { get; set; }

        public int? qdisplay { get; set; }
        public int? qorder { get; set; }

        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? spantext { get; set; }

        public int? spanid { get; set; }
    }
}
