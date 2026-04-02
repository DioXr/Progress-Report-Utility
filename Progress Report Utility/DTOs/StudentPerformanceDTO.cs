using System.Collections.Generic;

namespace EdTechAnalytics.Api.DTOs
{
    public class StudentPerformanceDTO
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public double OverallAverage { get; set; }
        public string StrongestSubject { get; set; } = string.Empty;
        public string WeakestSubject { get; set; } = string.Empty;

        // e.g., "Mathematics: 85/100"
        public List<string> SubjectBreakdown { get; set; } = new List<string>();
    }
}