using System.Collections.Generic;

namespace EdtechUtility.Models.ViewModels
{
    public class ProgressReportViewModel
    {
        public StudentProfile Student { get; set; }
        public ClassCohortMetrics ClassMetrics { get; set; }
        public StudentPerformanceMetrics StudentMetrics { get; set; }
        public List<DetailedSubjectResult> Subjects { get; set; }
        public string AiStrategicIntervention { get; set; }
    }

    public class StudentProfile
    {
        public string FullName { get; set; }
        public string EnrollmentNo { get; set; }
        public string GradeLevel { get; set; }
        public string AcademicTerm { get; set; }
        public string FacultyAdvisor { get; set; }
    }

    // NEW: Class-wide stats for comparison
    public class ClassCohortMetrics
    {
        public int TotalStudents { get; set; }
        public double ClassAverageGpa { get; set; }
        public double HighestGpaInClass { get; set; }
        public double ClassStandardDeviation { get; set; }
    }

    // NEW: Student specific stats
    public class StudentPerformanceMetrics
    {
        public double StudentGpa { get; set; }
        public string Percentile { get; set; }
        public int ClassRank { get; set; }
        public double AttendancePercentage { get; set; }
    }

    // NEW: Deeper subject details
    public class DetailedSubjectResult
    {
        public string SubjectCode { get; set; }
        public string SubjectName { get; set; }
        public int InternalMarks { get; set; }
        public int TheoryMarks { get; set; }
        public int PracticalMarks { get; set; }
        public int TotalMarks => InternalMarks + TheoryMarks + PracticalMarks;
        public int ClassAverageForSubject { get; set; }
        public string Grade { get; set; }
        public string PerformanceTrend { get; set; } // e.g., "Above Avg", "Below Avg"
    }
}