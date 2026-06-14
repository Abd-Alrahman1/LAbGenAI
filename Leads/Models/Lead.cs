namespace Leads.Models
{
    public class Lead
    {
        public int Id { get; set; }
        public string LeadName { get; set; }
        public string LeadIndustry { get; set; }
        public int LeadBudget { get; set; }
        public string LeadProblem { get; set; }

        public string PhoneNumber { get; set; }
        public string StoreUrl { get; set; }
        public string Email { get; set; }

        public bool? IsQualified { get; set; }
        public int? Score { get; set; }
        public string IntentLevel { get; set; }
        public string Reason { get; set; }
    }
}
