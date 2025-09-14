namespace GiapDepTrai.Models
{
    public class TblManagerBranch
    {
        public int BranchId { get; set; }
        public int EmployeeId { get; set; }

        public virtual TblBranch Branch { get; set; } = null!;
        public virtual TblEmployee Employee { get; set; } = null!;
    }
}
