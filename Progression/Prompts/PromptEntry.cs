using System;
using GuidesAdvice.PlayerAwareness;
namespace GuidesAdvice.Progression.Prompts
{
    public sealed class PromptEntry
    {
        private readonly Func<PlayerCapabilities, string> resolve;
        public PromptEntry(Func<PlayerCapabilities, string> resolve) => this.resolve = resolve;
        public string Resolve(PlayerCapabilities player) => resolve(player);
        public static implicit operator PromptEntry(string text) => new PromptEntry(_ => text);
        public static PromptEntry When(Func<PlayerCapabilities, bool> condition, string text, string otherwise = null)
            => new PromptEntry(p => condition(p) ? text : otherwise);
    }
}
