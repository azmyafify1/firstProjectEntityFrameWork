using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01_StudentSystem.Models
{
    internal class Student
    {
        public int StudentId { get; set; }

        [MaxLength(100)]        
        [Unicode(true)]
        public string Name { get; set; }

        [MaxLength(10)]
        [MinLength(10)]
        [Unicode(false)]
        public string PhoneNumber { get; set; }
        public DateTime RegisteredOn { get; set; }
        public DateTime? Birthday { get; set; }
        //public List<Course> courses { get; set; }

        public List<Homework> Homeworks { get; set; }
        

    }
}
