using System.Threading.Tasks;
using EdTechAnalytics.Api.DTOs;

namespace EdTechAnalytics.Api.Services
{
    public interface IClassAnalyticsService
    {
        Task<ClassPerformanceDTO> CalculateClassMetricsAsync(string classCode);
        Task<StudentPerformanceDTO> CalculateStudentMetricsAsync(int studentId);
    }
}