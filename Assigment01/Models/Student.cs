using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment01.Models
{
    internal class Student
    {
        #region By
		
        public int StudentId { get; set; }
        public int Age { get; set; }
        public int DeptID { get; set; }
        public string? FName { get; set; }
        public string? LName { get; set; }
        public string? Address { get; set; }
        #endregion
        #region Data
        //[Key]
        //public int StudentId { get; set; }
        //public int Age { get; set; }
        //public int DeptID { get; set; }
        //[Column("fristname", TypeName = "varchat(50)")]
        //public string? FName { get; set; }
        //[Column("lastname", TypeName = "varchat(50)")]
        //public string? LName { get; set; }

        //public string? Address { get; set; } 
        #endregion

        #region RelationShip
        [InverseProperty(nameof(StudentCourse.Student))]
        public ICollection<StudentCourse> StudentCourses { get; set; } = new HashSet<StudentCourse>();

        #endregion
        [InverseProperty(nameof(Department.Students))]
        public Department? Dept { get; set; }        }
}
