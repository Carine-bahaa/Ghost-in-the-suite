using UnityEngine;

namespace Ghost
{
    /// <summary>
    /// Unified corporate-noir espionage & slate-teal palette harmonized with Person 4's Canvas Map.
    /// High-contrast light typography for clear legibility across all menus and HUD panels.
    /// </summary>
    public static class UITheme
    {
        public static readonly Color BgVoid = new Color(0.039f, 0.071f, 0.090f, 1f);          // #0A1217
        public static readonly Color BgPanel = new Color(0.075f, 0.125f, 0.157f, 0.94f);      // #132028 (matches Person 4 panels)
        public static readonly Color BgCard = new Color(0.098f, 0.161f, 0.200f, 0.96f);       // #192933
        public static readonly Color BgElevated = new Color(0.141f, 0.224f, 0.271f, 0.98f);   // #243945 (secondary buttons)

        public static readonly Color ButtonTeal = new Color(0.114f, 0.486f, 0.451f, 1f);      // #1D7C73 (Person 4 primary teal button)
        public static readonly Color BorderSteel = new Color(0.28f, 0.43f, 0.49f, 0.90f);
        public static readonly Color AccentCyan = new Color(0.369f, 0.918f, 0.831f, 1f);      // #5EEAD4 (mint-teal highlight)
        public static readonly Color AccentCyanSoft = new Color(0.18f, 0.58f, 0.55f, 0.28f);
        public static readonly Color AccentAmber = new Color(0.965f, 0.769f, 0.325f, 1f);     // #F6C453 (warm gold)
        public static readonly Color AccentRed = new Color(0.973f, 0.443f, 0.443f, 1f);       // #F87171 (bright readable coral-red)
        public static readonly Color AccentEmerald = new Color(0.431f, 0.906f, 0.718f, 1f);   // #6EE7B7 (mint green)

        // Bright, high-contrast lighter text colors
        public static readonly Color TextPrimary = new Color(0.973f, 0.984f, 0.992f, 1f);     // #F8FBFE
        public static readonly Color TextSecondary = new Color(0.847f, 0.906f, 0.933f, 1f);   // #D8E7EE
        public static readonly Color TextMuted = new Color(0.678f, 0.773f, 0.824f, 1f);       // #ADC5D2

        public static Color TierColor(Tier tier)
        {
            switch (tier)
            {
                case Tier.Easy: return AccentEmerald;
                case Tier.Hard: return AccentRed;
                default: return AccentAmber;
            }
        }

        public static Color DetectionColor(float detection)
        {
            if (detection >= 70f) return AccentRed;
            if (detection >= 40f) return AccentAmber;
            return AccentCyan;
        }
    }
}
