using Leads.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text;

namespace Leads.Controllers
{
    public class LeadController : Controller
    {
        private static List<Lead> _leads = new List<Lead>
        {
            new Lead { Id = 1, LeadName = "متجر الأمل", LeadIndustry = "عطور", LeadBudget = 15000, LeadProblem = "مبيعات ضعيفة ومحتاجين حملات فورية", PhoneNumber = "0501234567", StoreUrl = "alamal.com", Email = "info@alamal.com" },
            new Lead { Id = 2, LeadName = "مؤسسة البناء", LeadIndustry = "مقاولات", LeadBudget = 3000, LeadProblem = "عايزين لوجو وبوستين في الشهر", PhoneNumber = "0509876543", StoreUrl = "benaa.com", Email = "contact@benaa.com" },
            new Lead { Id = 3, LeadName = "عيادات النور", LeadIndustry = "طبي", LeadBudget = 25000, LeadProblem = "محتاجين فريق تسويق كامل يدير حساباتنا وحملاتنا", PhoneNumber = "0555555555", StoreUrl = "alnoor.com", Email = "hello@alnoor.com" }
        };

        public IActionResult Index()
        {
            return View(_leads);
        }

        [HttpPost]
        public async Task<IActionResult> QualifyLead(int id)
        {
            var lead = _leads.FirstOrDefault(l => l.Id == id);
            if (lead == null) return NotFound();

            var payload = new
            {
                targetService = "خدمات تسويق إلكتروني شاملة",
                minimumBudget = 10000,
                targetMarket = "السوق السعودي",
                leadName = lead.LeadName,
                leadIndustry = lead.LeadIndustry,
                leadBudget = lead.LeadBudget,
                leadProblem = lead.LeadProblem
            };

            using (var client = new HttpClient())
            {
                var jsonPayload = JsonSerializer.Serialize(payload);
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                string webhookUrl = "https://abdalrahmanhassan.app.n8n.cloud/webhook-test/qualify-lead";

                var response = await client.PostAsync(webhookUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var n8nResult = JsonSerializer.Deserialize<JsonElement>(jsonResponse);

                    string aiText = n8nResult.GetProperty("output").GetString();

                    if (!string.IsNullOrEmpty(aiText))
                    {
                        aiText = aiText.Replace("```json", "").Replace("```", "").Trim();

                        var finalResult = JsonSerializer.Deserialize<AiResponse>(aiText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        if (finalResult != null)
                        {
                            lead.IsQualified = finalResult.IsQualified;
                            lead.Score = finalResult.Score;
                            lead.IntentLevel = finalResult.IntentLevel;
                            lead.Reason = finalResult.Reason;
                        }
                    }
                }
            }

            return View("AnalysisResult", lead);
        }
    }
}