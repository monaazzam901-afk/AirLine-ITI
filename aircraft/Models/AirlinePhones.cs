using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirlineEFCore.Models
{
    public class AirlinePhones
    {
            public int Al_id { get; set; }

            [MaxLength(20)]
            public string Phones { get; set; }
        }
    }

