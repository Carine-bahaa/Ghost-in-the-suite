using UnityEngine;
using UnityEngine.InputSystem;

namespace Ghost
{
    /// <summary>
    /// Lives on the Mission UI root. Ticks MissionSession, starts mission music,
    /// hides the stand-in corridor if real level geometry (LevelPresent) exists,
    /// and routes Pause / Objectives / preview-Ability inputs.
    /// </summary>
    public class MissionSessionController : MonoBehaviour
    {
        [Header("Scene Integration")]
        public GameObject StandInBackdrop;
        public PauseMenuController PauseMenu;
        public ObjectivesScreenController ObjectivesScreen;
        public SafePanelUIController SafePanel;
        public MissionDevTestBar DevTestBar;

        bool levelDetected;

        void Start()
        {
            GameSettings.Load();

            if (MissionSession.Loadout == null || MissionSession.Ended)
                MissionSession.Begin(BundleGenerator.PreviewMedium());

            AudioDirector.Instance?.PlayMissionMusic();

            levelDetected = FindAnyObjectByType<LevelPresent>() != null;
            if (StandInBackdrop != null)
                StandInBackdrop.SetActive(!levelDetected);
            if (DevTestBar != null)
                DevTestBar.SetVisibleByDefault(!levelDetected);
        }

        void Update()
        {
            if (MissionSession.Ended) return;

            MissionSession.Tick(Time.deltaTime);

            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            // Toggle dev preview bar with F1
            if (kb.f1Key.wasPressedThisFrame && DevTestBar != null)
                DevTestBar.Toggle();

            // Preview Safe Panel with G (when not paused)
            if (!MissionSession.IsPaused && kb.gKey.wasPressedThisFrame && SafePanel != null)
            {
                AudioDirector.Instance?.PlayUi(UiSound.Click);
                SafePanel.Toggle();
            }

            // Objectives quick-peek with Tab or O (when not paused)
            if (!MissionSession.IsPaused && (kb.tabKey.wasPressedThisFrame || kb.oKey.wasPressedThisFrame))
            {
                if (ObjectivesScreen != null)
                {
                    AudioDirector.Instance?.PlayUi(UiSound.Click);
                    ObjectivesScreen.Toggle();
                }
            }

            // Pause toggle with Escape
            if (kb.escapeKey.wasPressedThisFrame)
            {
                if (SafePanel != null && SafePanel.IsOpen && !MissionSession.IsPaused)
                {
                    AudioDirector.Instance?.PlayUi(UiSound.Back);
                    SafePanel.Close();
                }
                else if (ObjectivesScreen != null && ObjectivesScreen.IsOpen && !MissionSession.IsPaused)
                {
                    AudioDirector.Instance?.PlayUi(UiSound.Back);
                    ObjectivesScreen.SetOpen(false);
                }
                else if (PauseMenu != null)
                {
                    PauseMenu.HandleEscape();
                }
            }

            // Fallback F key ability trigger until Person 1 claims ability input
            if (!MissionSession.IsPaused && !MissionSession.AbilityInputClaimed && kb.fKey.wasPressedThisFrame)
            {
                if (MissionHooks.TryUseAbility())
                    AudioDirector.Instance?.PlayUi(UiSound.Confirm);
            }
        }
    }
}
