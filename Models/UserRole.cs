using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P.Models
{
    public enum UserRole
    {
        Guest = 4,
        Client = 3,
        Manager = 2,
        Admin = 1
    }

    public static class RoleExtensions
    {
        public static bool CanViewProducts(this User user) => user != null;

        public static bool CanFilterSortSearch(this User user) =>
            user != null && (user.IdRole == (int)UserRole.Manager || user.IdRole == (int)UserRole.Admin);

        public static bool CanEditProducts(this User user) =>
            user != null && user.IdRole == (int)UserRole.Admin;

        public static bool CanManageOrders(this User user) =>
            user != null && (user.IdRole == (int)UserRole.Manager || user.IdRole == (int)UserRole.Admin);

        public static bool CanEditOrders(this User user) =>
            user != null && user.IdRole == (int)UserRole.Admin;
    }
}