using System;
using GuidesAdvice.PlayerAwareness;

namespace GuidesAdvice.Progression.Hints
{
    public sealed class HintDefinition
    {
        public string Id { get; }
        public string Text { get; }
        public Func<bool> IsAvailable { get; }
        public Func<PlayerCapabilities, bool> PlayerCondition { get; }

        public HintDefinition(string id, string text, Func<bool> isAvailable = null, Func<PlayerCapabilities, bool> playerCondition = null)
        {
            Id = id;
            Text = text;
            IsAvailable = isAvailable ?? (() => true);
            PlayerCondition = playerCondition ?? (_ => true);
        }
    }
}
