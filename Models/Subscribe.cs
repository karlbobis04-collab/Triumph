using System;
using System.Collections.Generic;

#nullable disable

namespace Triumph.Models
{
    public partial class Subscribe
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
