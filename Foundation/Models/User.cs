using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foundation.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string? Role { get; set; } = "Assitant";

        public override string ToString() => $"[{Id}] {Name,-12} | Role: {Role}";
    }
}
