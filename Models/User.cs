using System;
using System.Security.Cryptography;
using System.Text;

namespace BakeryManagementSystem
{
    public enum Role
    {
        Admin,
        BranchManager,
        Staff
    }

    public class User
    {
        private string username;
        private string passwordHash;
        private Role role;
        private int branchId; 

        public User(string username, string passwordHash, Role role, int branchId)
        {
            this.username = username;
            this.passwordHash = passwordHash;
            this.role = role;
            this.branchId = branchId;
        }

        public string Username { get { return username; } }
        public string PasswordHash { get { return passwordHash; } }
        public Role Role { get { return role; } }
        public int BranchId { get { return branchId; } }

        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        public bool CheckPassword(string password)
        {
            return passwordHash == HashPassword(password);
        }

        public string RoleName()
        {
            return RoleText(role);
        }

        public static string RoleText(Role role)
        {
            switch (role)
            {
                case Role.Admin: return "Admin";
                case Role.BranchManager: return "Branch Manager";
                default: return "Staff";
            }
        }
    }
}
