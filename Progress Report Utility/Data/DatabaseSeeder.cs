using System;
using System.Collections.Generic;
using System.Linq;
using EdTechAnalytics.Api.Models;

namespace EdTechAnalytics.Api.Data
{
    public static class DatabaseSeeder
    {
        public static void Seed(AppDbContext context)
        {
            // 1. If we already have data, don't do anything!
            if (context.Students.Any()) return;

            // 2. Create Subjects
            var math = new Subject { Name = "Mathematics" };
            var science = new Subject { Name = "Science" };
            var english = new Subject { Name = "English" };
            context.Subjects.AddRange(math, science, english);
            context.SaveChanges(); // Save to get the IDs

            // 3. Create Fake Students
            var students = new List<Student>();
            var random = new Random();

            for (int i = 1; i <= 10; i++)
            {
                var student = new Student
                {
                    Name = $"Student {i}",
                    ClassCode = "10-A",
                    Marks = new List<Mark>
                    {
                        new Mark { SubjectId = math.Id, Score = random.Next(30, 100), TotalPossible = 100 },
                        new Mark { SubjectId = science.Id, Score = random.Next(40, 100), TotalPossible = 100 },
                        new Mark { SubjectId = english.Id, Score = random.Next(50, 100), TotalPossible = 100 }
                    }
                };
                students.Add(student);
            }

            context.Students.AddRange(students);
            context.SaveChanges();
        }
    }
}