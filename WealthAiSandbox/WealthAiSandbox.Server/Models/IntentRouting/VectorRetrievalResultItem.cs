namespace WealthAiSandbox.Server.Models.IntentRouting
{
    public class VectorRetrievalResultItem
    {
        public int Id { get; set; }
        public required byte[] VectorBinary { get; set; }
    }
}
