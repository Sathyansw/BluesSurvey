using System.ComponentModel.DataAnnotations.Schema;

namespace BlueSurveyLib.Models
{
    [Table("tblMahawebdata")]
    public class tblMahawebdata
    {
        public int? dataid { get; set; }
        public int? responseid { get; set; }
        public int? q1 { get; set; }
        public int? q2 { get; set; }
        public int? q3 { get; set; }
        public int? q4 { get; set; }
        public int? q5 { get; set; }
        public int? q6 { get; set; }
        public int? q7 { get; set; }
        public int? q8 { get; set; }
    }
}
