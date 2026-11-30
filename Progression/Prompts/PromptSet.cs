namespace GuidesAdvice.Progression.Prompts
{
    public sealed class PromptSet
    {
        public string[] Primary { get; }
        public string[] Secondary { get; }
        public string[] Related { get; }
        public PromptSet(string[] primary, string[] secondary, string[] related = null)
        {
            Primary = primary;
            Secondary = secondary;
            Related = related ?? System.Array.Empty<string>();
        }
    }
}
