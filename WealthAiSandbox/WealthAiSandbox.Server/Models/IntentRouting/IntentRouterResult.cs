using WealthAiSandbox.Server.Models.Assignments;

namespace WealthAiSandbox.Server.Models.IntentRouting
{
    public class IntentRouterResult
    {
        public string RouteType { get; set; } = string.Empty; // "Navigation" or "Filter"
        public string TargetUrl { get; set; } = string.Empty;
        public AssignmentFilter? AssignmentFilter { get; set; }
    }
}
