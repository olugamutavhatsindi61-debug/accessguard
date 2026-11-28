using Enterprise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
namespace Enterprise.Models;

public class AuditEntry
{
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    public int UserId { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string Action { get; init; } = string.Empty;  
    public string Resource { get; init; } = string.Empty;   
    public bool Granted { get; init; }

    public string ToCsvRow()
        => $"{Timestamp:u},{UserId},{EscapeCsv(UserName)},{EscapeCsv(Action)},{EscapeCsv(Resource)},{Granted}";

    private static string EscapeCsv(string val)
        => val.Contains(',') ? $"\"{val}\"" : val;

    public override string ToString()
        => $"{Timestamp:u} | User {UserId,-3} ({UserName,-10}) | {Action,-14} | {Resource,-10} | {(Granted ? "GRANTED" : "DENIED")}";
}