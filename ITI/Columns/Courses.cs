using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Columns
{
    public class Courses
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public int Duration { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public int Top_id { get; set; }
    }
}
