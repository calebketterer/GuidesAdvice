namespace GuidesAdvice.Progression.Prompts
{
    public sealed class PromptSet
    {
        public PromptEntry[] Primary { get; }
        public PromptEntry[] Secondary { get; }
        public PromptEntry[] Related { get; }
        public PromptSet(PromptEntry[] primary, PromptEntry[] secondary, PromptEntry[] related = null)
        {
            Primary = primary;
            Secondary = secondary;
            Related = related ?? System.Array.Empty<PromptEntry>();
        }
    }
}
