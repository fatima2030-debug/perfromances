namespace Empolyee_PerformanceAPI.Models
{
    public class Employee
    {
        public int id { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string email { get; set; }
        public DateTime HireDate { get; set; }
        public string position { get; set; }
        public decimal salary { get; set; }

        public int departmentId { get; set; }
        public Department Department { get; set; }
    }
}
