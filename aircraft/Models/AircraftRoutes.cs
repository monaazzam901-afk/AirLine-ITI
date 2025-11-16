using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirlineEFCore.Models
{
    public class AircraftRoutes
    {
        [Key]
        public int AC_ID { get; set; }

        public int Route_id { get; set; }
        public DateTime Departure { get; set; }
        public int Num_of_pass { get; set; }
        public decimal Price { get; set; }
        public DateTime Arrival { get; set; }
    }
}
