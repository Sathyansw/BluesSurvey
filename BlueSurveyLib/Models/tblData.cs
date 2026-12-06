using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlueSurveyLib.Models
{
    [Table("tblData")]
    public class tblData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        public int? resid1 { get; set; }
        public int? resid2 { get; set; }
        public int? resid3 { get; set; }
        public int? resid4 { get; set; }
        public int? resid5 { get; set; }
        public int? resid6 { get; set; }
        public int? resid7 { get; set; }
        public int? resid8 { get; set; }
        public int? langid { get; set; }
        public int? userid { get; set; }
    }
}
