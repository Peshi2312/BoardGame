using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BoardGame.Models
{
    public  class Customer
    {
        [Key]
        public int CustomerId { get; set; }
        [Required]
        [MaxLength(250)]
        public string Name { get; set; }
        [Required]
        [MaxLength(150)]
        public string Email { get; set; }
        [Required]
        [MaxLength(250)]
        public string Address { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();




    }
}
