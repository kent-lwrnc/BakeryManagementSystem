using System;

namespace BakeryManagementSystem
{
    public class Branch
    {
        private int branchId;
        private string name;

        public Branch(int branchId, string name)
        {
            this.branchId = branchId;
            this.name = name;
        }

        public int BranchId { get { return branchId; } }
        public string Name { get { return name; } set { name = value; } }
    }
}
