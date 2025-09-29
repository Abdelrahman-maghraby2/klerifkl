using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment01.Models
{
    //[Table("iti table")]
    internal class Course
    {
        #region by conventions
        public int CourseId { get; set; }
        public int Duration { get; set; }
        public int TopicId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        #endregion
        #region Data Anomentions
        //[Key]
        //public int CourseId { get; set; }
        //[Required]
        //public int Duration { get; set; }

        //public int TopicId { get; set; }
        //[Required]
        //[Column("CourseName",TypeName ="varchar(20)")]
        //public string Name { get; set; }
        //public string? Description { get; set; }
        #endregion
        [InverseProperty(nameof(Course_Instractor.Crs))]
        public ICollection<Course_Instractor> Crs_ins { get; set; } = new HashSet<Course_Instractor>();

        [InverseProperty(nameof(Topic.Courses))]
        public ICollection<Topic> Topics { get; set; } = new HashSet<Topic>();
        
       public ICollection<StudentCourse> StudentCourses { get; set; } = new HashSet<StudentCourse>();
    }
}
