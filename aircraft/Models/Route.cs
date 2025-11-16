using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirlineEFCore.Models
{
    public class Route
    {
        [Key]
        public int Id { get; set; }

        public double Distance { get; set; }

        [MaxLength(50)]
        public string Destination { get; set; }

        [MaxLength(50)]
        public string Origin { get; set; }

        [MaxLength(50)]
        public string Classification { get; set; }
    }
}
