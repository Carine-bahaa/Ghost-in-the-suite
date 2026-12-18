namespace Ghost
{
    /// <summary>
    /// The door the other branches use. Call these instead of writing UI fields.
    ///
    /// Countdown: this session ticks it, and pauses it while the pause menu is open.
    /// Read <see cref="Countdown"/>. Do not subtract it yourself.
    ///
    /// Detection: push the meter with <see cref="SetDetection"/> or <see cref="AddDetection"/>.
    /// At 100 the caught process runs (chance -1, meter to 0, 20s alarm).
    /// Until <see cref="ClaimAuthority"/>, the meter also falls by 5 per second
    /// so this HUD can be previewed with no gameplay scene.
    /// After ClaimAuthority, only your calls move the meter.
    ///
    /// Ability: <see cref="TryUseAbility"/> returns false if it was already spent.
    /// The HUD also listens for F until <see cref="ClaimAbilityInput"/>.
    ///
    /// Win: set the file, then <see cref="ReachExit"/>.
    /// Lose: chances hit 0, or the countdown hits 0. A loss has no score and no rank.
    ///
    /// Footsteps: <see cref="AudioDirector.PlayFootstep"/>.
    /// Hide the stand-in corridor by putting an empty object with <see cref="LevelPresent"/> in the mission scene.
    /// </summary>
    public static class MissionHooks
    {
        public static Loadout Loadout => MissionSession.Loadout;
        public static float Detection => MissionSession.Detection;
        public static int Chances => MissionSession.Chances;
        public static float Countdown => MissionSession.Countdown;
        public static int Distractions => MissionSession.Distractions;
        public static bool AbilityAvailable => MissionSession.AbilityAvailable;
        public static bool AlarmActive => MissionSession.AlarmActive;
        public static float AlarmRemaining => MissionSession.AlarmRemaining;
        public static bool HasKeycard => MissionSession.HasKeycard;
        public static bool HasFragmentA => MissionSession.HasFragmentA;
        public static bool HasFragmentB => MissionSession.HasFragmentB;
        public static bool HasFileLocation => MissionSession.HasFileLocation;
        public static bool SafeOpen => MissionSession.SafeOpen;
        public static bool CamerasDisabled => MissionSession.CamerasDisabled;
        public static bool HasFile => MissionSession.HasFile;
        public static bool IsPaused => MissionSession.IsPaused;
        public static bool Ended => MissionSession.Ended;
        public static MissionEndReason? EndReason => MissionSession.EndReason;
        public static MissionScore? LastScore => MissionSession.LastScore;

        public static void ClaimAuthority()
        {
            MissionSession.AuthorityClaimed = true;
        }

        public static void ClaimAbilityInput()
        {
            MissionSession.AbilityInputClaimed = true;
        }

        public static void SetDetection(float value) => MissionSession.SetDetection(value);
        public static void AddDetection(float delta) => MissionSession.SetDetection(MissionSession.Detection + delta);
        public static void NotifyCaught() => MissionSession.NotifyCaught();
        public static bool TryUseAbility() => MissionSession.TryUseAbility();
        public static bool SpendDistraction() => MissionSession.SpendDistraction();
        public static void SetDistractions(int count) => MissionSession.SetDistractions(count);
        public static void CompleteChallenge(int oneBased) => MissionSession.CompleteObjective(oneBased - 1);
        public static void SetObjectiveText(string text) => MissionSession.ObjectiveOverride = text;
        public static void SetPanelStatus(string text)
        {
            MissionSession.PanelStatusText = text;
        }
        public static void SetInteractPrompt(bool visible, string text = "[ E ] Hold to interact")
        {
            MissionSession.InteractPromptVisible = visible;
            if (!string.IsNullOrEmpty(text)) MissionSession.InteractPromptText = text;
        }
        public static void OpenSafePanel() => MissionSession.RequestSafePanel();
        public static void SetKeycard(bool value) => MissionSession.SetKeycard(value);
        public static void SetClues(bool fragmentA, bool fragmentB, bool fileLocation) => MissionSession.SetClues(fragmentA, fragmentB, fileLocation);
        public static void SetSafeOpen(bool value) => MissionSession.SetSafeOpen(value);
        public static void SetCamerasDisabled(bool value) => MissionSession.SetCamerasDisabled(value);
        public static void SetFile(bool value) => MissionSession.SetFile(value);
        public static void ReachExit() => MissionSession.ReachExit();

        public static void PlayFootstep(MoveStance stance)
        {
            if (AudioDirector.Instance != null)
                AudioDirector.Instance.PlayFootstep(stance);
        }
    }

    /// <summary>
    /// Drop this on any object in the mission scene once real level geometry exists.
    /// The painted corridor behind the HUD hides itself.
    /// </summary>
    public class LevelPresent : UnityEngine.MonoBehaviour
    {
    }
}
