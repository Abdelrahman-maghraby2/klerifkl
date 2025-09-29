using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment01.Models
{
    internal class Department
    {
        #region BY
        public int DepartmentId { get; set; }
        public string? Name { get; set; }
        public int Ins_ID { get; set; }
        public string? HiringDate { get; set; }
        #endregion
        #region Data
        //[Key]
        //public int DeptId { get; set; }
        //[Required]
        //[Column("nameofdept",TypeName = "nvarchar(50)")]
        //public string? Name { get; set; }

        //public int Ins_ID { get; set; }
        //public string? HiringDate { get; set; } 
        #endregion
        [InverseProperty(nameof(Student.Dept))]
        public ICollection<Student> Students { get; set; } = new HashSet<Student>();
        [InverseProperty(nameof(Instractor.Departments))]
        public ICollection<Instractor> Instractors { get; set; } = new HashSet<Instractor>();
    }
}
