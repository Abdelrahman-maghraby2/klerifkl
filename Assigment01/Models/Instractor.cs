using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment01.Models
{
    internal class Instractor
    {
        #region by
        public int InstractorId { get; set; }
        public int DeptID { get; set; }
        public int Bouns { get; set; }
        public int Salary { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? HourDate { get; set; }
        #endregion
        #region data
        //[Key]
        //public int IntId { get; set; }
        //[ForeignKey("depatment_table")]
        //public int DeptID { get; set; }
        //public int Bouns { get; set; }
        //[Required]
        //public int Salary { get; set; }
        //[Required]
        //[Column("nameofinstractor", TypeName = "nvarchar(50)")]
        //public string? Name { get; set; }
        //[Column(DataType=(  DataType.EmailAddress))]
        //public string? Address { get; set; }
        //public string? HourDate { get; set; }
        #endregion
        [InverseProperty(nameof(Models.Course_Instractor.Ins))]
        public ICollection<Course_Instractor> crs_ins { get; set; } = new HashSet<Course_Instractor>();
        [InverseProperty(nameof(Models.Department.Instractors))]
        public ICollection<Department> Departments { get; set; } = new HashSet<Department>();

    }
}
