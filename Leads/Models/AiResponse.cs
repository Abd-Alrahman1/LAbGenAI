namespace Leads.Models
{
    public class AiResponse
    {
        public bool IsQualified { get; set; }
        public int Score { get; set; }
        public string IntentLevel { get; set; }
        public string Reason { get; set; }

    }
}
