using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Columns
{
    public class Students
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Fname { get; set; }

        [Required, MaxLength(50)]
        public string Lname { get; set; }

        public int Age { get; set; }

        [MaxLength(200)]
        public string Address { get; set; }

        public int Dep_id { get; set; }
    }
}

