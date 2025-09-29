using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment01.Models
{
    internal class Course_Instractor
    {
        #region annomations
        public int Course_InstractorId { get; set; }
        public int Evaluate { get; set; }
        public int Ins_ID { get; set; }
        #endregion
        #region Data
        //[Key]
        //public int Course_InstId { get; set; }
        //public int Evaluate { get; set; }
        //[Required]
        //public int Ins_ID { get; set; } 
        #endregion
        
        [InverseProperty(nameof(Course.Crs_ins))]
        public Course Crs { get; set; }= null!;
        [InverseProperty(nameof(Models.Instractor.crs_ins))]
        public Instractor Ins { get; set; }= null!;
    }
}
