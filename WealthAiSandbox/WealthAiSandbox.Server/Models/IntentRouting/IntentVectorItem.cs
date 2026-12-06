namespace WealthAiSandbox.Server.Models.IntentRouting
{
    public class IntentVectorItem
    {
        public int Id { get; set; }
        public int TypeId { get; set; }
        public bool IsSample { get; set; }
        public required string Text { get; set; }
        public required byte[] VectorBinary { get; set; }
        public string? TargetUrl { get; set; }
    }
}
