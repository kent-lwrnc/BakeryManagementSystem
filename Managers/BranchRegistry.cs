using System;
using System.Collections.Generic;

namespace BakeryManagementSystem
{
    public class BranchRegistry
    {
        private const string FileName = "branches.csv";
        private List<Branch> branches = new List<Branch>();
        private int nextBranchId = 1;

        public Branch AddBranch(string name)
        {
            Branch b = new Branch(nextBranchId, name);
            nextBranchId++;
            branches.Add(b);
            return b;
        }

        public void AddBranch()
        {
            Console.WriteLine("--- Add Branch ---");
            string name = Input.ReadString("Branch name: ");
            Branch b = AddBranch(name);
            Console.WriteLine("Branch added. Branch ID: " + b.BranchId);
        }

        public Branch FindBranch(int id)
        {
            foreach (Branch b in branches)
            {
                if (b.BranchId == id)
                {
                    return b;
                }
            }
            return null;
        }

        public bool RemoveBranch(Branch branch)
        {
            return branches.Remove(branch);
        }

        public List<Branch> GetAll()
        {
            return new List<Branch>(branches);
        }

        public void ViewBranches()
        {
            if (branches.Count == 0)
            {
                Console.WriteLine("There are no branches yet.");
                return;
            }
            List<string[]> rows = new List<string[]>();
            foreach (Branch b in branches)
            {
                rows.Add(new string[] { b.BranchId.ToString(), b.Name });
            }
            TableDisplay.Print(new string[] { "ID", "Branch" }, rows, new bool[] { true, false });
        }
        
        public Branch SelectBranch()
        {
            if (branches.Count == 0)
            {
                Console.WriteLine("There are no branches yet.");
                Input.Pause();
                return null;
            }
            ViewBranches();
            Console.WriteLine();
            string error = "";
            while (true)
            {
                int id = Input.ReadInt("Enter the branch ID (0 to cancel): ", 0, int.MaxValue, error);
                if (id == 0)
                {
                    return null;
                }
                Branch b = FindBranch(id);
                if (b != null)
                {
                    return b;
                }
                error = "ID not found.";
            }
        }
        
        public void Save()
        {
            List<string> lines = new List<string>();
            foreach (Branch b in branches)
            {
                lines.Add(FileHandler.JoinFields(b.BranchId.ToString(), b.Name));
            }
            FileHandler.WriteLines(FileName, lines);
        }
        
        public void Load()
        {
            branches.Clear();
            nextBranchId = 1;
            int skipped = 0;
            foreach (string line in FileHandler.ReadLines(FileName))
            {
                List<string> f = FileHandler.SplitLine(line);
                int id;
                if (f.Count < 2 || !FileHandler.TryParseInt(f[0], out id))
                {
                    skipped++;
                    continue;
                }
                branches.Add(new Branch(id, f[1]));
                if (id >= nextBranchId)
                {
                    nextBranchId = id + 1;
                }
            }
            FileHandler.WarnSkipped(FileName, skipped);
        }
    }
}
