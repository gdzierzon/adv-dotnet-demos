namespace CovarianceAndContravariance
{
    // Employee / Manager hierarchy (models SG p. 4-42 to 4-46 without using Lab 2.1's Person)
    public class Employee
    {
        public string Name { get; set; } = "";
        public int EmployeeId { get; set; }

        public override string ToString() => $"[{EmployeeId}] {Name}";
    }
}
