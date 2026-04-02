using System.Collections.Generic;

namespace EdTechAnalytics.Api.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ClassCode { get; set; } = string.Empty; // e.g., "10-A"

        // Navigation property for Entity Framework
        public List<Mark> Marks { get; set; } = new List<Mark>();
    }
}