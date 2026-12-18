using System;

namespace Ghost
{
    public enum Tier
    {
        Easy,
        Medium,
        Hard
    }

    public enum AbilityId
    {
        Invisibility,
        Disguise,
        Freeze,
        Distraction
    }

    public enum SupportId
    {
        NoiseDampener,
        RouteNotes,
        BurnedBadge
    }

    public enum WeaponId
    {
        GlassCutter,
        SignalJammer,
        FlashCharge,
        LockShim,
        Sidearm,
        ShockProd
    }

    /// <summary>
    /// Movement person owns the speeds. These match the core-mechanics sheet
    /// so footstep audio and later noise code share one name.
    /// Crouch 2 u/s noise 2, Walk 4/4, Run 8/8.
    /// </summary>
    public enum MoveStance
    {
        Crouch,
        Walk,
        Run
    }

    public enum MissionEndReason
    {
        Escaped,
        ChancesDepleted,
        Lockdown
    }

    public enum UiSound
    {
        Hover,
        Click,
        Confirm,
        Back
    }

    [Serializable]
    public class BundleItemInfo
    {
        public string ItemId;
        public string DisplayName;
        public string Description;
    }

    /// <summary>
    /// Package selected on Person 4's Choose Your Loadout screen.
    /// Contains Person 4's randomized bundle items (Easy: 3, Medium: 2, Hard: 2)
    /// plus ability/support/weapon metadata for HUD and gameplay hooks.
    /// </summary>
    public class Loadout
    {
        public Tier Tier;
        public AbilityId Ability;
        public SupportId Support;
        public WeaponId Weapon;

        public string TierLabel;
        public string ItemCountLabel;
        public string Strategy;
        public BundleItemInfo[] Items;

        public string AbilityName;
        public string AbilityBlurb;
        public string SupportName;
        public string SupportBlurb;
        public string WeaponName;
        public string WeaponBlurb;
    }
}
