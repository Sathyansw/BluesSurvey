using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlueSurveyLib.Models
{
    [Table("tblMahaweb7response")]
    public class tblMahaweb7response
    {
        public int? responseid { get; set; }

        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? responsetext { get; set; }

        public int? qid { get; set; }
    }
}
