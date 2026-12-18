using System.Collections.Generic;
using UnityEngine;

namespace Ghost
{
    /// <summary>
    /// Generates 3 randomized loadout bundles matching Person 4's Bundle_Easy (3 items),
    /// Bundle_Medium (2 items), and Bundle_Hard (2 items) pools and descriptions.
    /// </summary>
    public static class BundleGenerator
    {
        static readonly BundleItemInfo SmokeBomb = new BundleItemInfo
        {
            ItemId = "smoke_bomb",
            DisplayName = "Smoke Bomb",
            Description = "Creates smoke to help block a guard's view."
        };

        static readonly BundleItemInfo DecoyCoin = new BundleItemInfo
        {
            ItemId = "decoy_coin",
            DisplayName = "Decoy Coin",
            Description = "Makes a noise where it lands to distract nearby guards."
        };

        static readonly BundleItemInfo Medkit = new BundleItemInfo
        {
            ItemId = "medkit",
            DisplayName = "Medkit",
            Description = "A recovery item for use during the mission."
        };

        static readonly BundleItemInfo CameraJammer = new BundleItemInfo
        {
            ItemId = "camera_jammer",
            DisplayName = "Camera Jammer",
            Description = "Temporarily disrupts nearby security cameras."
        };

        static readonly BundleItemInfo LockPick = new BundleItemInfo
        {
            ItemId = "lockpick",
            DisplayName = "Lock pick",
            Description = "Helps open a compatible locked door."
        };

        static readonly BundleItemInfo EmpCharge = new BundleItemInfo
        {
            ItemId = "emp_charge",
            DisplayName = "EMP Charge",
            Description = "Disables nearby electronic security devices."
        };

        // Matches Person 4's Bundle_Easy.asset (4-item pool, grants 3)
        static readonly BundleItemInfo[] EasyPool = { SmokeBomb, DecoyCoin, Medkit, CameraJammer };
        // Matches Person 4's Bundle_Medium.asset (4-item pool, grants 2)
        static readonly BundleItemInfo[] MediumPool = { SmokeBomb, LockPick, CameraJammer, EmpCharge };
        // Matches Person 4's Bundle_Hard.asset (3-item pool, grants 2)
        static readonly BundleItemInfo[] HardPool = { LockPick, EmpCharge, CameraJammer };

        public static Loadout[] RollThree()
        {
            return new[]
            {
                Roll(Tier.Easy),
                Roll(Tier.Medium),
                Roll(Tier.Hard)
            };
        }

        public static Loadout PreviewMedium()
        {
            return Build(
                Tier.Medium,
                "2 items",
                "Balanced infiltration kit.",
                new[] { LockPick, CameraJammer },
                AbilityId.Freeze, "Freeze", "Hold the room for a moment. One use.",
                SupportId.RouteNotes, "Route notes",
                WeaponId.SignalJammer, "Camera Jammer");
        }

        static Loadout Roll(Tier tier)
        {
            switch (tier)
            {
                case Tier.Easy:
                    return Build(
                        tier,
                        "3 items",
                        "High-utility stealth kit with decoy & recovery.",
                        DrawUnique(EasyPool, 3),
                        Random.value < 0.5f ? AbilityId.Invisibility : AbilityId.Disguise,
                        Random.value < 0.5f ? "Invisibility" : "Disguise",
                        "Once per mission stealth ability.",
                        SupportId.NoiseDampener, "Noise dampener",
                        WeaponId.SignalJammer, "Camera Jammer");

                case Tier.Hard:
                    return Build(
                        tier,
                        "2 items",
                        "Minimalist tech kit. Timing and stealth only.",
                        DrawUnique(HardPool, 2),
                        AbilityId.Distraction,
                        "Distraction",
                        "Once per mission decoy pulse.",
                        SupportId.BurnedBadge, "Burned badge",
                        WeaponId.FlashCharge, "EMP Charge");

                default:
                    return Build(
                        tier,
                        "2 items",
                        "Balanced infiltration kit.",
                        DrawUnique(MediumPool, 2),
                        Random.value < 0.5f ? AbilityId.Freeze : AbilityId.Distraction,
                        Random.value < 0.5f ? "Freeze" : "Distraction",
                        "Once per mission tactical ability.",
                        SupportId.RouteNotes, "Route notes",
                        WeaponId.LockShim, "Lock pick");
            }
        }

        static BundleItemInfo[] DrawUnique(BundleItemInfo[] pool, int count)
        {
            var list = new List<BundleItemInfo>(pool);
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }

            int take = Mathf.Min(count, list.Count);
            var result = new BundleItemInfo[take];
            for (int i = 0; i < take; i++) result[i] = list[i];
            return result;
        }

        static Loadout Build(
            Tier tier,
            string countLabel,
            string strategy,
            BundleItemInfo[] items,
            AbilityId ability, string abilityName, string abilityBlurb,
            SupportId support, string supportName,
            WeaponId weapon, string weaponName)
        {
            return new Loadout
            {
                Tier = tier,
                TierLabel = tier == Tier.Easy ? "EASY" : (tier == Tier.Hard ? "HARD" : "MEDIUM"),
                ItemCountLabel = countLabel,
                Strategy = strategy,
                Items = items,
                Ability = ability,
                AbilityName = abilityName,
                AbilityBlurb = abilityBlurb,
                Support = support,
                SupportName = supportName,
                SupportBlurb = strategy,
                Weapon = weapon,
                WeaponName = weaponName,
                WeaponBlurb = strategy
            };
        }
    }
}
