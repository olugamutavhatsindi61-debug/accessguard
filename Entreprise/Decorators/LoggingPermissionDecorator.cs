using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Engine.Services;
using Enterprise.Models;
using Enterprise.Observers;
using Foundation.Models;

namespace Enterprise.Decorators;

public class LoggingPermissionDecorator : IPermissionService
{
    private readonly IPermissionService _inner;  // the real RoleEngine
    private readonly AuditLog _audit;

    public LoggingPermissionDecorator(IPermissionService inner, AuditLog audit)
    {
        _inner = inner;
        _audit = audit;
    }

    // Intercepted methods — each call auto-logs
    public bool HasPermission(User user, string permission)
    {
        bool result = _inner.HasPermission(user, permission);

        // "timestamp, userId, action, resource, granted/denied"
        _audit.Record(new AuditEntry
        {
            UserId = user.Id,
            UserName = user.Name,
            Action = permission,
            Resource = user.Role,
            Granted = result
        });

        return result;
    }

    public bool HasPermission(string roleName, string permission)
    {
        bool result = _inner.HasPermission(roleName, permission);

        _audit.Record(new AuditEntry
        {
            UserId = 0,
            UserName = "(role-check)",
            Action = permission,
            Resource = roleName,
            Granted = result
        });

        return result;
    }

    // Pass-through methods (no audit needed)
    public IEnumerable<User> SearchByRole(string role) => _inner.SearchByRole(role);
    public IEnumerable<string> GetGrantedPermissions(string role) => _inner.GetGrantedPermissions(role);
}
