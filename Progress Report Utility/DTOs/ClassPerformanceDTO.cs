using System.Collections.Generic;

namespace EdTechAnalytics.Api.DTOs
{
    public class ClassPerformanceDTO
    {
        public string ClassCode { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public double OverallAverage { get; set; }
        public double PassPercentage { get; set; }
        public List<SubjectPerformanceDTO> SubjectStats { get; set; } = new List<SubjectPerformanceDTO>();
    }

    public class SubjectPerformanceDTO
    {
        public string SubjectName { get; set; } = string.Empty;
        public double AverageScore { get; set; }
        public double StandardDeviation { get; set; }
    }
}