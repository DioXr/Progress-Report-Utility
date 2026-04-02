namespace EdTechAnalytics.Api.Models
{
    public class Mark
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int SubjectId { get; set; }
        public double Score { get; set; }
        public double TotalPossible { get; set; }

        // Navigation properties
        public Student Student { get; set; }
        public Subject Subject { get; set; }
    }
}
//