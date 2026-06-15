namespace Empolyee_PerformanceAPI.Models
{
    public class PerformanceReview
    {
        public int id { get; set; }
        public int employeeId { get; set; }
        public int reviewerId { get; set; }
        public int datetime reviewdate { get; set; }
        public int score { get; set; }
        public string comments { get; set; }
    }
}
