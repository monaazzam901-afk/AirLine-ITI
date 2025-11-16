using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirlineEFCore.Models
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(200)]
        public string Description { get; set; }

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        public int Al_id { get; set; }
    }
}
