using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Engine.Models;

public class Role
{
    public string Name { get; set; } = string.Empty;

    public Role? Superior { get; set; } = null;

    public List<string> Permissions { get; set; } = new();

    public Role(string name, List<string> permissions, Role? superior = null)
    {
        Name = name;
        Superior = superior;
        Permissions = permissions;
    }

    public override string ToString()
        => Superior is not null
            ? $"{Name} has Superior: {Superior.Name}"
            : $"{Name} has (no superior)";
}
