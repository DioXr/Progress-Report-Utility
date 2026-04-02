using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using EdTechAnalytics.Api.Services;

namespace EdTechAnalytics.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassReportController : ControllerBase
    {
        private readonly IClassAnalyticsService _analyticsService;
        private readonly GroqReportService _groqService; // <-- AI Service added

        // Inject both the Math Service and the AI Service
        public ClassReportController(IClassAnalyticsService analyticsService, GroqReportService groqService)
        {
            _analyticsService = analyticsService;
            _groqService = groqService;
        }

        // --- 1. INDIVIDUAL STUDENT ENDPOINT (Kept exactly as you had it) ---
        [HttpGet("student/{studentId}/summary")]
        public async Task<IActionResult> GetStudentSummary(int studentId)
        {
            var summary = await _analyticsService.CalculateStudentMetricsAsync(studentId);

            if (summary == null)
            {
                return NotFound($"No data found for student ID {studentId}");
            }

            return Ok(summary);
        }

        // --- 2. CLASS-WIDE AI ENDPOINT (Upgraded with Groq) ---
        [HttpGet("{classCode}/summary")]
        public async Task<IActionResult> GetClassSummary(string classCode)
        {
            // 1. Get the Deterministic Math from SQL
            var mathSummary = await _analyticsService.CalculateClassMetricsAsync(classCode);

            if (mathSummary == null)
            {
                return NotFound($"No data found for class {classCode}");
            }

            // 2. Get the Generative AI Text from Groq
            string aiReportText = "";
            try
            {
                aiReportText = await _groqService.GenerateExecutiveSummaryAsync(mathSummary);
            }
            catch (Exception ex)
            {
                // Fallback: If AI fails, don't crash the app. Just return the math.
                aiReportText = "AI Analysis is currently unavailable. Please review the raw data below. Error: " + ex.Message;
            }

            // 3. Combine both into a single payload for the Frontend Dashboard
            var finalResponse = new
            {
                ClassData = mathSummary,
                AiAnalysis = aiReportText
            };

            return Ok(finalResponse);
        }
    }
}