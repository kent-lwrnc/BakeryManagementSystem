using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.IO;

namespace BakeryManagementSystem
{
    public class UserManager
    {
        private const string FileName = "users.csv";
        private List<User> users = new List<User>();

        public bool HasUsers()
        {
            return users.Count > 0;
        }

        public User FindUser(string username)
        {
            foreach (User u in users)
            {
                if (u.Username.ToLower() == username.Trim().ToLower())
                {
                    return u;
                }
            }
            return null;
        }

        public User Login()
        {
            string error = "";
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                string username = Input.ReadString("Username: ", error, 2);
                string password = Input.ReadPassword("Password: ");
                User u = FindUser(username);
                if (u != null && u.CheckPassword(password))
                {
                    return u;
                }
                error = "Wrong username or password (" + attempt + " of 3).";
            }
            return null;
        }

        public bool AddUser(string username, string password, Role role, int branchId, out string message)
        {
            if (username.Trim().Length < 3)
            {
                message = "The username must have at least 3 characters.";
                return false;
            }
            if (password.Length < 4)
            {
                message = "The password must have at least 4 characters.";
                return false;
            }
            if (FindUser(username) != null)
            {
                message = "That username is already taken.";
                return false;
            }
            users.Add(new User(username.Trim(), User.HashPassword(password), role, branchId));
            message = "Account created for " + username.Trim() + ".";
            return true;
        }

        public void AddAccount(User current, int branchId, BranchRegistry branches)
        {
            Role role = Role.Staff;
            int targetBranch = branchId;
            if (current.Role == Role.Admin && branchId == 0)
            {
                Console.WriteLine("1. Admin");
                Console.WriteLine("2. Branch Manager");
                Console.WriteLine("3. Staff");
                int r = Input.ReadInt("Role of the new account (0 to cancel): ", 0, 3);
                if (r == 0)
                {
                    return;
                }
                if (r == 1)
                {
                    role = Role.Admin;
                    targetBranch = 0;
                }
                else
                {
                    role = (r == 2) ? Role.BranchManager : Role.Staff;
                    Branch b = branches.SelectBranch();
                    if (b == null)
                    {
                        return;
                    }
                    targetBranch = b.BranchId;
                }
            }
            else if (current.Role == Role.Admin)
            {
                Console.WriteLine("1. Branch Manager");
                Console.WriteLine("2. Staff");
                int r = Input.ReadInt("Role of the new account (0 to cancel): ", 0, 2);
                if (r == 0)
                {
                    return;
                }
                role = (r == 1) ? Role.BranchManager : Role.Staff;
            }

            Console.WriteLine();
            Console.WriteLine("--- New " + User.RoleText(role) + " account ---");

            string username;
            string error = "";
            while (true)
            {
                username = Input.ReadString("New username (at least 3 characters, 0 to cancel): ", error);
                if (username == "0")
                {
                    Console.WriteLine("Cancelled.");
                    return;
                }
                if (username.Length < 3)
                {
                    error = "Too short.";
                }
                else if (FindUser(username) != null)
                {
                    error = "Already taken.";
                }
                else
                {
                    break;
                }
            }

            string password;
            string passwordError = "";
            while (true)
            {
                password = Input.ReadPassword("New password (at least 4 characters, 0 to cancel): ", passwordError);
                if (password == "0")
                {
                    Console.WriteLine("Cancelled.");
                    return;
                }
                if (password.Length < 4)
                {
                    passwordError = "Too short.";
                    continue;
                }
                break;
            }

            string again = Input.ReadPassword("Type the password again (0 to cancel): ");
            if (again != password)
            {
                if (again == "0")
                {
                    Console.WriteLine("Cancelled.");
                    return;
                }
                again = Input.ReadPassword("Type the password again (0 to cancel): ", "Did not match");
            }

            string message;
            AddUser(username, password, role, targetBranch, out message);
            Console.WriteLine(message);
        }

        public bool RemoveUser(string username, int branchId, out string message)
        {
            User u = FindUser(username);
            if (u == null)
            {
                message = "No account named \"" + username + "\" was found.";
                return false;
            }
            if (u.Role == Role.Admin)
            {
                message = "Admin accounts cannot be removed.";
                return false;
            }
            if (branchId != 0 && u.BranchId != branchId)
            {
                message = "That account does not belong to this branch.";
                return false;
            }
            users.Remove(u);
            message = "Account " + u.Username + " was removed.";
            return true;
        }

        public void RemoveAccount(User current, int branchId, BranchRegistry branches)
        {
            ViewUsers(branchId, branches);
            Console.WriteLine();
            string username;
            User target;
            string error = "";
            while (true)
            {
                username = Input.ReadString("Username of the account to remove (0 to cancel): ", error);
                if (username == "0")
                {
                    return;
                }
                target = FindUser(username);
                if (target != null)
                {
                    break;
                }
                error = "Not found.";
            }
            if (target.Username.ToLower() == current.Username.ToLower())
            {
                Console.WriteLine("You cannot remove your own account.");
                return;
            }
            if (current.Role == Role.BranchManager && target.Role != Role.Staff)
            {
                Console.WriteLine("Branch managers can only remove staff accounts.");
                return;
            }
            if (!Input.ReadYesNo("Really remove the account \"" + target.Username + "\""))
            {
                Console.WriteLine("Cancelled.");
                return;
            }
            string message;
            RemoveUser(username, branchId, out message);
            Console.WriteLine(message);
        }

        private static int CompareUsers(User a, User b)
        {
            int result = a.BranchId.CompareTo(b.BranchId);
            if (result != 0)
            {
                return result;
            }
            result = ((int)a.Role).CompareTo((int)b.Role);
            if (result != 0)
            {
                return result;
            }
            return string.Compare(a.Username, b.Username, StringComparison.OrdinalIgnoreCase);
        }

        public int RemoveBranchUsers(int branchId)
        {
            int removed = 0;
            for (int i = users.Count - 1; i >= 0; i--)
            {
                if (users[i].BranchId == branchId && users[i].Role != Role.Admin)
                {
                    users.RemoveAt(i);
                    removed++;
                }
            }
            return removed;
        }

        public void ViewUsers(int branchId, BranchRegistry branches)
        {
            List<User> sorted = new List<User>(users);
            sorted.Sort(CompareUsers);
            List<string[]> rows = new List<string[]>();
            foreach (User u in users)
            {
                if (branchId != 0 && u.BranchId != branchId)
                {
                    continue;
                }
                string branchName = "All branches";
                if (u.BranchId != 0)
                {
                    Branch b = branches.FindBranch(u.BranchId);
                    branchName = (b == null) ? "(unknown)" : b.Name;
                }
                rows.Add(new string[] { u.Username, u.RoleName(), branchName });
            }
            if (rows.Count == 0)
            {
                Console.WriteLine("There are no accounts to show.");
                return;
            }
            TableDisplay.Print(new string[] { "Username", "Role", "Branch" }, rows);
        }

        public void Save()
        {
            List<string> lines = new List<string>();
            foreach (User u in users)
            {
                lines.Add(FileHandler.JoinFields(u.Username, u.PasswordHash, u.Role.ToString(), u.BranchId.ToString()));
            }
            FileHandler.WriteLines(FileName, lines);
        }

        public void Load()
        {
            users.Clear();
            int skipped = 0;
            foreach (string line in FileHandler.ReadLines(FileName))
            {
                List<string> f = FileHandler.SplitLine(line);
                Role role;
                int branchId;
                if (f.Count < 4
                    || !Enum.TryParse(f[2], out role)
                    || !FileHandler.TryParseInt(f[3], out branchId))
                {
                    skipped++;
                    continue;
                }
                users.Add(new User(f[0], f[1], role, branchId));
            }
            FileHandler.WarnSkipped(FileName, skipped);
        }
    }
}
