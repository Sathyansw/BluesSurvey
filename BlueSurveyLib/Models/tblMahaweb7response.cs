using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlueSurveyLib.Models
{
    [Table("tblMahaweb7response")]
    public class tblMahaweb7response
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Responseid { get; set; }

        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? ResponseText { get; set; }

        public int? qid { get; set; }

        [ForeignKey(nameof(qid))]
        public tblMahaweb7Questions? Question { get; set; }
    }
}
