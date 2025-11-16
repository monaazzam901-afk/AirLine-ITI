using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aircraft.DataBaseContext
{
    public class Aircraft
    {
        [Key]
        public int Id { get; set; }
        public int Capacity { get; set; }

        [MaxLength(50)]
        public string Model { get; set; }

        [MaxLength(50)]
        public string Maj_Pilot { get; set; }

        [MaxLength(50)]
        public string Host1 { get; set; }

        [MaxLength(50)]
        public string Host2 { get; set; }

        public int Al_id { get; set; }
    }
}

