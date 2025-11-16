using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Columns
{
    public class Instructors
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(200)]
        public string Address { get; set; }

        public decimal Bonus { get; set; }
        public decimal Salary { get; set; }
        public decimal HourRate { get; set; }

        public int Dep_id { get; set; }
    }
}

