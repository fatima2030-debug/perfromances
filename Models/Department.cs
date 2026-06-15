namespace Empolyee_PerformanceAPI.Models
{
    public class Department
    {
        public int id { get; set; }
        public string name { get; set; }
        public decimal budget { get; set; }

        public ICollection<Employee> Employees { get; set; }
    }
}
