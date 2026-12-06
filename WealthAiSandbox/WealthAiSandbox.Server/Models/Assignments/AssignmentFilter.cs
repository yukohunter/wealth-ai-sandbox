namespace WealthAiSandbox.Server.Models.Assignments
{
    public class AssignmentFilter
    {
        public string? Type { get; set; }
        public string? AccountName { get; set; }
        public string? PortfolioName { get; set; }
        public string? Custodian { get; set; }
        public string? Program { get; set; }
        public string? Strategy { get; set; }
        public string? MonitorStatus { get; set; }
    }
}
