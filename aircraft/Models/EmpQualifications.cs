using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirlineEFCore.Models
{
    public class EmpQualifications
    {
        [Key]
        public int Emp_id { get; set; }

        [MaxLength(200)]
        public string Qualifications { get; set; }
    }
}
