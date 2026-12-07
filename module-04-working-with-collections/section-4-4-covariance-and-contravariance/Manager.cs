namespace CovarianceAndContravariance
{
    public class Manager : Employee
    {
        public string Department { get; set; } = "";

        public override string ToString() => $"[{EmployeeId}] {Name} (Dept: {Department})";
    }
}
