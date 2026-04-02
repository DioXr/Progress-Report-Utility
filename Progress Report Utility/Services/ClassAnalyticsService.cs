using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EdTechAnalytics.Api.Models;
using EdTechAnalytics.Api.DTOs;
using EdTechAnalytics.Api.Data;

namespace EdTechAnalytics.Api.Services
{
    public class ClassAnalyticsService : IClassAnalyticsService
    {
        private readonly AppDbContext _context;

        public ClassAnalyticsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<StudentPerformanceDTO> CalculateStudentMetricsAsync(int studentId)
        {
            // 1. Fetch the specific student and their marks
            var student = await _context.Students
                .Include(s => s.Marks)
                    .ThenInclude(m => m.Subject)
                .FirstOrDefaultAsync(s => s.Id == studentId);

            if (student == null || !student.Marks.Any()) return null;

            // 2. Do the math
            var totalScore = student.Marks.Sum(m => m.Score);
            var totalPossible = student.Marks.Sum(m => m.TotalPossible);
            var average = (totalScore / totalPossible) * 100;

            // 3. Find Best and Worst subjects
            var bestMark = student.Marks.OrderByDescending(m => m.Score / m.TotalPossible).First();
            var worstMark = student.Marks.OrderBy(m => m.Score / m.TotalPossible).First();

            // 4. Create the Subject Breakdown strings
            var breakdown = student.Marks
                .Select(m => $"{m.Subject.Name}: {m.Score}/{m.TotalPossible}")
                .ToList();

            return new StudentPerformanceDTO
            {
                StudentId = student.Id,
                StudentName = student.Name,
                OverallAverage = Math.Round(average, 2),
                StrongestSubject = bestMark.Subject.Name,
                WeakestSubject = worstMark.Subject.Name,
                SubjectBreakdown = breakdown
            };
        }

        public async Task<ClassPerformanceDTO> CalculateClassMetricsAsync(string classCode)
        {
            // 1. Fetch all students in the class with their marks and subjects
            var students = await _context.Students
                .Include(s => s.Marks)
                    .ThenInclude(m => m.Subject)
                .Where(s => s.ClassCode == classCode)
                .ToListAsync();

            if (!students.Any()) return null;

            int totalStudents = students.Count;
            int passedStudents = 0;
            double classTotalScore = 0;

            // 2. Calculate Pass/Fail and Overall Average
            foreach (var student in students)
            {
                var studentAvg = student.Marks.Average(m => (m.Score / m.TotalPossible) * 100);
                classTotalScore += studentAvg;

                if (studentAvg >= 40.0) // Assuming 40% is the passing mark
                {
                    passedStudents++;
                }
            }

            // 3. Group marks by Subject to find Subject Averages and Standard Deviation
            var allMarks = students.SelectMany(s => s.Marks).ToList();
            var subjectStats = new List<SubjectPerformanceDTO>();

            var groupedBySubject = allMarks.GroupBy(m => m.Subject.Name);

            foreach (var group in groupedBySubject)
            {
                var scores = group.Select(m => (m.Score / m.TotalPossible) * 100).ToList();
                double subjectAvg = scores.Average();

                subjectStats.Add(new SubjectPerformanceDTO
                {
                    SubjectName = group.Key,
                    AverageScore = Math.Round(subjectAvg, 2),
                    StandardDeviation = Math.Round(CalculateStandardDeviation(scores), 2)
                });
            }

            // 4. Return the populated DTO
            return new ClassPerformanceDTO
            {
                ClassCode = classCode,
                TotalStudents = totalStudents,
                OverallAverage = Math.Round(classTotalScore / totalStudents, 2),
                PassPercentage = Math.Round(((double)passedStudents / totalStudents) * 100, 2),
                SubjectStats = subjectStats.OrderByDescending(s => s.AverageScore).ToList()
            };
        }

        // Private helper method to calculate Standard Deviation
        private double CalculateStandardDeviation(List<double> scores)
        {
            if (scores.Count <= 1) return 0;

            double average = scores.Average();
            double sumOfSquaresOfDifferences = scores.Select(val => (val - average) * (val - average)).Sum();

            return Math.Sqrt(sumOfSquaresOfDifferences / (scores.Count - 1));
        }
    }
}