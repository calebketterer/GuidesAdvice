namespace GuidesAdvice
{
    public static class GuideAdviceText
    {
        public static string GetRandomHint(GuideAdvicePlayer player)
        {
            return Progression.Hints.HintManager.GetHint(player);
        }
    }
}
