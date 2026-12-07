namespace Section9_4_LinqToAdoNet.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Title { get; set; }

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
