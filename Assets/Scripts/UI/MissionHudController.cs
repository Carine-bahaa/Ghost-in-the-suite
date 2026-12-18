using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ghost
{
    /// <summary>
    /// Drives the live in-mission HUD: Detection Meter, Chances pips, Lockdown Countdown,
    /// Current Objective, Inventory/Clue chips, Ability/Loadout status, and Alarm feedback.
    /// </summary>
    public class MissionHudController : MonoBehaviour
    {
        [Header("Detection Meter")]
        public Image DetectionFill;
        public TMP_Text DetectionPercentText;
        public TMP_Text DetectionBandText;
        public Image ScreenVignette;

        [Header("Countdown & Alarm")]
        public TMP_Text CountdownText;
        public GameObject AlarmBanner;
        public TMP_Text AlarmBannerText;

        [Header("Security Panel & Interaction (Person 4 Canvas Map)")]
        public TMP_Text PanelStatusText;
        public GameObject InteractPromptPill;
        public TMP_Text InteractPromptText;

        [Header("Chances")]
        public Image[] ChancePips = new Image[3];

        [Header("Objective & Toast")]
        public TMP_Text ObjectiveTagText;
        public TMP_Text ObjectiveTitleText;
        public CanvasGroup ToastGroup;
        public TMP_Text ToastText;

        [Header("Inventory & Clue Chips")]
        public TMP_Text DistractionsText;
        public TMP_Text KeycardChipText;
        public TMP_Text CluesChipText;
        public TMP_Text SafeChipText;
        public TMP_Text CamerasChipText;
        public TMP_Text FileChipText;

        [Header("Loadout & Ability")]
        public TMP_Text TierBadgeText;
        public TMP_Text AbilityStatusText;
        public Image AbilityAccentBar;
        public TMP_Text SupportText;
        public TMP_Text WeaponText;

        [Header("HUD Visibility")]
        public CanvasGroup HudGroup;

        float displayedDetection;
        int lastChances = -1;
        bool lastAbility = true;
        Coroutine toastRoutine;

        void OnEnable()
        {
            MissionSession.Changed += RefreshAll;
            RefreshAll();
        }

        void OnDisable()
        {
            MissionSession.Changed -= RefreshAll;
        }

        void Update()
        {
            if (HudGroup != null)
            {
                float targetHudAlpha = MissionSession.Ended ? 0f : 1f;
                HudGroup.alpha = Mathf.MoveTowards(HudGroup.alpha, targetHudAlpha, Time.unscaledDeltaTime * 5f);
            }

            UpdateCountdown();
            UpdateDetectionVisuals();
            UpdateAlarmBanner();
            UpdatePanelAndInteractPrompt();

            if (MissionSession.CaughtPulse)
            {
                MissionSession.CaughtPulse = false;
                ShowToast("DETECTED · CHANCE LOST · LOCKDOWN ALARM (20s)", UITheme.AccentRed);
            }

            if (MissionSession.ExitDenied)
            {
                MissionSession.AcknowledgeExitDenied();
                ShowToast("EXIT LOCKED · RETRIEVE CONFIDENTIAL FILE FIRST", UITheme.AccentAmber);
            }
        }

        void UpdateCountdown()
        {
            if (CountdownText == null) return;
            int totalSeconds = Mathf.Max(0, Mathf.CeilToInt(MissionSession.Countdown));
            int mins = totalSeconds / 60;
            int secs = totalSeconds % 60;
            CountdownText.text = $"{mins:00}:{secs:00}";

            if (MissionSession.AlarmActive)
            {
                float pulse = 0.65f + 0.35f * Mathf.Sin(Time.unscaledTime * 8f);
                CountdownText.color = Color.Lerp(UITheme.AccentRed, Color.white, pulse * 0.35f);
            }
            else if (totalSeconds <= 30)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f);
                CountdownText.color = Color.Lerp(UITheme.AccentRed, UITheme.AccentAmber, pulse * 0.4f);
            }
            else if (totalSeconds <= 120)
            {
                CountdownText.color = UITheme.AccentAmber;
            }
            else
            {
                CountdownText.color = UITheme.TextPrimary;
            }
        }

        void UpdateDetectionVisuals()
        {
            displayedDetection = Mathf.MoveTowards(displayedDetection, MissionSession.Detection, Time.deltaTime * 180f);
            Color bandColor = UITheme.DetectionColor(displayedDetection);

            if (DetectionFill != null)
            {
                DetectionFill.fillAmount = Mathf.Clamp01(displayedDetection / 100f);
                DetectionFill.color = bandColor;
            }

            if (DetectionPercentText != null)
            {
                DetectionPercentText.text = Mathf.RoundToInt(displayedDetection) + "%";
                DetectionPercentText.color = bandColor;
            }

            if (DetectionBandText != null)
            {
                DetectionBandText.text = MissionSession.DetectionBand();
                DetectionBandText.color = bandColor;
            }

            if (ScreenVignette != null)
            {
                Color targetVignette = Color.clear;
                if (MissionSession.AlarmActive)
                {
                    float flash = 0.25f + 0.22f * Mathf.Sin(Time.unscaledTime * 7f);
                    targetVignette = new Color(UITheme.AccentRed.r, UITheme.AccentRed.g, UITheme.AccentRed.b, flash);
                }
                else if (displayedDetection >= 70f)
                {
                    float pulse = 0.20f + 0.14f * Mathf.Sin(Time.unscaledTime * 5f);
                    targetVignette = new Color(UITheme.AccentRed.r, UITheme.AccentRed.g, UITheme.AccentRed.b, pulse);
                }
                else if (displayedDetection >= 40f)
                {
                    targetVignette = new Color(UITheme.AccentAmber.r, UITheme.AccentAmber.g, UITheme.AccentAmber.b, 0.14f);
                }
                ScreenVignette.color = Color.Lerp(ScreenVignette.color, targetVignette, Time.unscaledDeltaTime * 8f);
            }
        }

        void UpdateAlarmBanner()
        {
            if (AlarmBanner == null) return;
            bool active = MissionSession.AlarmActive && !MissionSession.Ended;
            if (AlarmBanner.activeSelf != active) AlarmBanner.SetActive(active);
            if (active && AlarmBannerText != null)
                AlarmBannerText.text = $"ALARM ACTIVE · DOORS LOCKED · {Mathf.CeilToInt(MissionSession.AlarmRemaining)}s";
        }

        void UpdatePanelAndInteractPrompt()
        {
            if (PanelStatusText != null)
            {
                if (MissionSession.AlarmActive)
                    PanelStatusText.text = $"Security panel alarm: {Mathf.CeilToInt(MissionSession.AlarmRemaining)}s";
                else if (MissionSession.CamerasDisabled)
                    PanelStatusText.text = "Cameras disabled (40s window)";
                else
                    PanelStatusText.text = MissionSession.PanelStatusText ?? "Security panel ready";
            }

            if (InteractPromptPill != null)
            {
                bool showPrompt = MissionSession.InteractPromptVisible && !MissionSession.Ended && !MissionSession.IsPaused;
                if (InteractPromptPill.activeSelf != showPrompt) InteractPromptPill.SetActive(showPrompt);
                if (showPrompt && InteractPromptText != null)
                    InteractPromptText.text = MissionSession.InteractPromptText;
            }
        }

        public void RefreshAll()
        {
            // Chances
            if (lastChances != -1 && MissionSession.Chances < lastChances && lastChances <= ChancePips.Length)
            {
                var lostPip = ChancePips[Mathf.Clamp(MissionSession.Chances, 0, ChancePips.Length - 1)];
                if (lostPip != null) StartCoroutine(UIAnimator.PunchScale(lostPip.rectTransform, 1.3f, 0.22f));
            }
            lastChances = MissionSession.Chances;

            for (int i = 0; i < ChancePips.Length; i++)
            {
                if (ChancePips[i] == null) continue;
                bool intact = i < MissionSession.Chances;
                ChancePips[i].color = intact ? UITheme.AccentCyan : new Color(0.94f, 0.27f, 0.27f, 0.22f);
            }

            // Objective
            int openIdx = MissionSession.FirstOpenObjective();
            if (ObjectiveTagText != null)
                ObjectiveTagText.text = openIdx >= 0
                    ? $"CHALLENGE {openIdx + 1}/{ObjectiveCatalog.Count}  ·  [TAB] OBJECTIVES"
                    : "EXTRACTION READY  ·  [TAB] OBJECTIVES";
            if (ObjectiveTitleText != null)
                ObjectiveTitleText.text = MissionSession.CurrentObjective();

            // Inventory & State Chips
            if (DistractionsText != null)
                DistractionsText.text = $"DECOYS: {MissionSession.Distractions}";

            SetChip(KeycardChipText, MissionSession.HasKeycard ? "KEYCARD: OK" : "KEYCARD: --", MissionSession.HasKeycard, UITheme.AccentEmerald);
            int clues = MissionSession.ClueCount();
            SetChip(CluesChipText, clues >= 3 ? "SAFE CODE: READY" : $"CLUES: {clues}/3", clues >= 3, UITheme.AccentCyan);
            SetChip(SafeChipText, MissionSession.SafeOpen ? "SAFE: OPEN" : "SAFE: LOCKED", MissionSession.SafeOpen, UITheme.AccentEmerald);
            SetChip(CamerasChipText, MissionSession.CamerasDisabled ? "CAMS: DARK" : "CAMS: LIVE", MissionSession.CamerasDisabled, UITheme.AccentAmber);
            SetChip(FileChipText, MissionSession.HasFile ? "FILE: SECURED" : "FILE: --", MissionSession.HasFile, UITheme.AccentEmerald);

            // Loadout & Ability
            Loadout l = MissionSession.Loadout;
            if (l != null)
            {
                if (TierBadgeText != null)
                {
                    TierBadgeText.text = l.TierLabel;
                    TierBadgeText.color = UITheme.TierColor(l.Tier);
                }
                if (AbilityStatusText != null)
                {
                    bool ready = MissionSession.AbilityAvailable;
                    AbilityStatusText.text = ready ? $"[F] {l.AbilityName.ToUpper()} · READY" : $"{l.AbilityName.ToUpper()} · SPENT";
                    AbilityStatusText.color = ready ? UITheme.AccentCyan : UITheme.TextMuted;
                }
                if (AbilityAccentBar != null)
                    AbilityAccentBar.color = MissionSession.AbilityAvailable ? UITheme.AccentCyan : UITheme.TextMuted;

                if (lastAbility && !MissionSession.AbilityAvailable && AbilityStatusText != null)
                    StartCoroutine(UIAnimator.PunchScale(AbilityStatusText.rectTransform, 1.12f, 0.2f));
                lastAbility = MissionSession.AbilityAvailable;

                if (SupportText != null)
                {
                    string items = l.Items != null && l.Items.Length > 0
                        ? string.Join(", ", System.Array.ConvertAll(l.Items, x => x.DisplayName))
                        : l.SupportName;
                    SupportText.text = $"ITEMS: {items}";
                }
                if (WeaponText != null) WeaponText.text = $"TIER: {l.TierLabel} ({l.ItemCountLabel})";
            }
        }

        static void SetChip(TMP_Text label, string text, bool active, Color activeColor)
        {
            if (label == null) return;
            label.text = text;
            label.color = active ? activeColor : UITheme.TextMuted;
        }

        void ShowToast(string message, Color color)
        {
            if (ToastGroup == null || ToastText == null) return;
            ToastText.text = message;
            ToastText.color = color;
            if (toastRoutine != null) StopCoroutine(toastRoutine);
            toastRoutine = StartCoroutine(ToastRoutine());
        }

        IEnumerator ToastRoutine()
        {
            ToastGroup.gameObject.SetActive(true);
            float t = 0f;
            while (t < 0.18f)
            {
                t += Time.unscaledDeltaTime;
                ToastGroup.alpha = Mathf.Clamp01(t / 0.18f);
                yield return null;
            }
            ToastGroup.alpha = 1f;
            yield return new WaitForSecondsRealtime(2.4f);
            t = 0f;
            while (t < 0.35f)
            {
                t += Time.unscaledDeltaTime;
                ToastGroup.alpha = 1f - Mathf.Clamp01(t / 0.35f);
                yield return null;
            }
            ToastGroup.alpha = 0f;
            ToastGroup.gameObject.SetActive(false);
            toastRoutine = null;
        }
    }
}
