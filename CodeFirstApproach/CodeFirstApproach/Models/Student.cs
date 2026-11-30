using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirstApproach.Models
{
    [Table("Students")]
    public class Student
    {
            [Key]
             [Column("StudentId", TypeName = "int")]
            public int Id { get; set; }

            [Required]
            [Column("StudentName", TypeName = "nvarchar(100)")]
            public string Name { get; set; }

            [Required]
            [Column("StudentEmail", TypeName = "nvarchar(150)")]
            public string Email { get; set; }

            [Column("CourseName", TypeName = "nvarchar(100)")]
            public string Course { get; set; }

            [Column("StudentAge", TypeName = "int")]
            public int Age { get; set; }

            [Column("PhoneNumber", TypeName = "nvarchar(20)")]
            public string Phone { get; set; }

            [Column("Address", TypeName = "nvarchar(250)")]
            public string Address { get; set; }
        }
    }


