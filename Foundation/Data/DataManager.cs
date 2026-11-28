using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foundation.Data
{
    public static class DataManager
    {
        // Roles: Admin, Manager, Analyst, Support
        public static readonly string[] Roles =
        {
            "Admin",    // index 0
            "Manager",  // index 1
            "Analyst",  // index 2
            "Support"   // index 3
        };

        // Permission names 
        public static readonly string[] Permissions =
        {
            "Read",          // index 0
            "Write",         // index 1
            "Delete",        // index 2
            "Export",        // index 3
            "ManageUsers"    // index 4
        };

        // Boolean Array[roles index, permission index]. true means permission granted
        private static readonly bool[,] PermissionMatrix =
        {
        //                Read   Write  Delete Export ManageUsers
        /* Admin   */ {   true,  true,  true,  true,  true  },
        /* Manager */ {   true,  true,  false, true,  false },
        /* Analyst */ {   true,  false, false, true,  false },
        /* Support */ {   true,  false, false, false, false },
    };

        // HasPermission(string userId, string permission) method
        public static bool HasPermission(string role, string permission)
        {
            int rowIndex = Array.IndexOf(Roles, role);
            int colIndex = Array.IndexOf(Permissions, permission);
            if (rowIndex < 0 || colIndex < 0) return false;
            return PermissionMatrix[rowIndex, colIndex];
        }

        // Returns all permissions granted to a roles
        public static IEnumerable<string> GetPermissionsForRole(string role) => Permissions.Where(p => HasPermission(role, p));

        // DataSet: 6 users, 4 roles
        public static readonly Foundation.Models.User[] SeedUsers =
        {
            new() { Id = 1, Name = "Xolani",  Role="Admin"},
            new() { Id = 2, Name = "Romuwana",Role="Manager"},
            new() { Id = 3, Name = "Sindy",   Role="Analyst"},
            new() { Id = 4, Name = "Dave",    Role="Support"},
            new() { Id = 5, Name = "Eve",     Role="Analyst"},
            new() { Id = 6, Name = "Sisipho", Role="Manager"},
        };
    }
}
