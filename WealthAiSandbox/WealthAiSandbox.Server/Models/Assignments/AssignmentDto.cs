namespace WealthAiSandbox.Server.Models.Assignments
{
    public class AssignmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Custodian { get; set; } = string.Empty;
        public string Program { get; set; } = string.Empty;
        public string Strategy { get; set; } = string.Empty;
        public string MonitorStatus { get; set; } = string.Empty;
    }
}
