using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment01.Models
{
    internal class StudentCourse
    {
         [Key]
        public int Std_id { get; set; }
      
        public int Cours_id { get; set; }
        public int Grade { get; set; }

        #region RelationShip
        #region studentcourse&&student
        [InverseProperty(nameof(Student.StudentCourses))]
        public Student Student { get; set; } = null!;
        #endregion
        #region course&&studentcourse
        [InverseProperty(nameof(Course.StudentCourses))]
        public Course Course { get; set; } = null!;
        #endregion
        #endregion
    }
}
