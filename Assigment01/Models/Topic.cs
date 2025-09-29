using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment01.Models
{
    internal class Topic
    {
        public int TopicId { get;  set; }
        public string? Name { get; set; }
        #region DATA
        //[Key]
        //public int TopicId { get; set; }
        //[Required]
        //[Column("EmployeeName", TypeName = "varchar")]
        //[MaxLength(50, ErrorMessage = "name must be less than 50 cahr")]
        //[MinLength(3, ErrorMessage = "name must be less than 3 cahr")]
        //public string? Name { get; set; } 
        #endregion
        [InverseProperty(nameof(Course.Topics))]
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
    }
}
