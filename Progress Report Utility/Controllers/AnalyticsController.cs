using Microsoft.AspNetCore.Mvc;
using EdtechUtility.Models.ViewModels;
using System.Collections.Generic;

namespace EdtechUtility.Controllers
{
    public class AnalyticsController : Controller
    {
        public IActionResult ProgressReport()
        {
            var model = new ProgressReportViewModel
            {
                Student = new StudentProfile
                {
                    FullName = "Shubham Panchal",
                    EnrollmentNo = "E23110469000910265",
                    GradeLevel = "B.C.A. Sem 6",
                    AcademicTerm = "2025-2026 Term II",
                    FacultyAdvisor = "Mr. Parimal Patel"
                },
                ClassMetrics = new ClassCohortMetrics
                {
                    TotalStudents = 120,
                    ClassAverageGpa = 72.5,
                    HighestGpaInClass = 96.0,
                    ClassStandardDeviation = 4.2
                },
                StudentMetrics = new StudentPerformanceMetrics
                {
                    StudentGpa = 88.4,
                    ClassRank = 5,
                    Percentile = "95th",
                    AttendancePercentage = 94.0
                },
                Subjects = new List<DetailedSubjectResult>
                {
                    new DetailedSubjectResult { SubjectCode = "CS-601", SubjectName = "Advanced Java", InternalMarks = 18, TheoryMarks = 52, PracticalMarks = 20, ClassAverageForSubject = 70, Grade = "A+", PerformanceTrend = "Top 10%" },
                    new DetailedSubjectResult { SubjectCode = "CS-602", SubjectName = "Gen AI Integration", InternalMarks = 19, TheoryMarks = 56, PracticalMarks = 20, ClassAverageForSubject = 75, Grade = "O", PerformanceTrend = "Top 5%" },
                    new DetailedSubjectResult { SubjectCode = "CS-603", SubjectName = "Database Mgmt", InternalMarks = 15, TheoryMarks = 40, PracticalMarks = 15, ClassAverageForSubject = 68, Grade = "B", PerformanceTrend = "Average" },
                    new DetailedSubjectResult { SubjectCode = "CS-604", SubjectName = "Software Eng.", InternalMarks = 17, TheoryMarks = 48, PracticalMarks = 18, ClassAverageForSubject = 72, Grade = "A", PerformanceTrend = "Above Avg" }
                },
                AiStrategicIntervention = "Shubham is performing in the 95th percentile overall, showing extreme proficiency in Generative AI and Advanced Java. To secure a top-3 class rank, strategic focus should shift towards Database Management theory, which is currently sitting at the class average."
            };

            return View(model);
        }
    }
}