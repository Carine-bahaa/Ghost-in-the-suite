using System.Collections;
using UnityEngine;

namespace Ghost
{
    /// <summary>
    /// Persistent audio manager for music, 20s alarm loop, stance footsteps, UI SFX, and mission stings.
    /// Automatically loads AudioCatalog from Resources/AudioCatalog if not assigned in the Inspector.
    /// </summary>
    public class AudioDirector : MonoBehaviour
    {
        public static AudioDirector Instance { get; private set; }

        [SerializeField] AudioCatalog catalog;

        AudioSource musicSourceA;
        AudioSource musicSourceB;
        bool usingA = true;
        AudioSource alarmSource;
        AudioSource sfxSource;

        bool walkFlip;
        bool lastAlarmState;
        bool lastEndedState;
        float musicDuck = 1f;
        Coroutine musicFadeRoutine;
        Coroutine duckRoutine;

        enum MusicTrack { None, Menu, Mission }
        MusicTrack currentTrack = MusicTrack.None;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Instance = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void EnsureExists()
        {
            if (Instance != null) return;
            var go = new GameObject("AudioDirector");
            go.AddComponent<AudioDirector>();
        }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (catalog == null)
                catalog = Resources.Load<AudioCatalog>("AudioCatalog");

            musicSourceA = CreateSource("MusicA", loop: true, priority: 64);
            musicSourceB = CreateSource("MusicB", loop: true, priority: 64);
            alarmSource = CreateSource("AlarmLoop", loop: true, priority: 32);
            sfxSource = CreateSource("SFXOneShot", loop: false, priority: 16);

            GameSettings.Load();
            GameSettings.Changed += ApplyVolumes;
            ApplyVolumes();
        }

        void OnDestroy()
        {
            if (Instance == this)
            {
                GameSettings.Changed -= ApplyVolumes;
                Instance = null;
            }
        }

        void Update()
        {
            // Automatically sync alarm loop and win/lose stings with MissionSession state.
            bool alarmNow = MissionSession.AlarmActive && !MissionSession.Ended && !MissionSession.IsPaused;
            if (alarmNow != lastAlarmState)
            {
                lastAlarmState = alarmNow;
                SetAlarm(alarmNow);
            }

            if (MissionSession.Ended && !lastEndedState)
            {
                lastEndedState = true;
                SetAlarm(false);
                PlaySting(MissionSession.EndReason == MissionEndReason.Escaped);
            }
            else if (!MissionSession.Ended)
            {
                lastEndedState = false;
            }
        }

        AudioSource CreateSource(string childName, bool loop, int priority)
        {
            var child = new GameObject(childName);
            child.transform.SetParent(transform, false);
            var src = child.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.loop = loop;
            src.spatialBlend = 0f;
            src.priority = priority;
            src.ignoreListenerPause = true;
            return src;
        }

        public void SetCatalog(AudioCatalog newCatalog)
        {
            catalog = newCatalog;
        }

        public void PlayMenuMusic()
        {
            if (catalog == null || catalog.MenuMusic == null) return;
            if (currentTrack == MusicTrack.Menu && ActiveMusicSource().isPlaying) return;
            currentTrack = MusicTrack.Menu;
            CrossfadeMusic(catalog.MenuMusic, 0.75f);
        }

        public void PlayMissionMusic()
        {
            if (catalog == null || catalog.MissionMusic == null) return;
            if (currentTrack == MusicTrack.Mission && ActiveMusicSource().isPlaying) return;
            currentTrack = MusicTrack.Mission;
            CrossfadeMusic(catalog.MissionMusic, 0.85f);
        }

        public void StopMusic(float fadeSeconds = 0.5f)
        {
            currentTrack = MusicTrack.None;
            CrossfadeMusic(null, fadeSeconds);
        }

        public void SetAlarm(bool active)
        {
            if (alarmSource == null || catalog == null || catalog.Alarm == null) return;
            if (active)
            {
                if (alarmSource.clip != catalog.Alarm) alarmSource.clip = catalog.Alarm;
                alarmSource.volume = GameSettings.Sfx * 0.62f;
                if (!alarmSource.isPlaying) alarmSource.Play();
            }
            else
            {
                if (alarmSource.isPlaying) alarmSource.Stop();
            }
        }

        public void PlayFootstep(MoveStance stance)
        {
            if (catalog == null || sfxSource == null) return;

            AudioClip clip;
            float vol;
            float pitch;
            switch (stance)
            {
                case MoveStance.Crouch:
                    clip = catalog.FootstepCrouch;
                    vol = 0.42f;
                    pitch = Random.Range(0.95f, 1.05f);
                    break;
                case MoveStance.Run:
                    clip = catalog.FootstepRun;
                    vol = 0.92f;
                    pitch = Random.Range(0.97f, 1.07f);
                    break;
                default:
                    walkFlip = !walkFlip;
                    clip = walkFlip ? catalog.FootstepWalkA : catalog.FootstepWalkB;
                    if (clip == null) clip = catalog.FootstepWalkA ?? catalog.FootstepWalkB;
                    vol = 0.68f;
                    pitch = Random.Range(0.94f, 1.06f);
                    break;
            }

            if (clip == null) return;
            sfxSource.pitch = pitch;
            sfxSource.PlayOneShot(clip, vol * GameSettings.Sfx);
        }

        public void PlayUi(UiSound sound)
        {
            if (catalog == null || sfxSource == null) return;
            AudioClip clip = null;
            float vol = 0.75f;
            switch (sound)
            {
                case UiSound.Hover:
                    clip = catalog.UiHover;
                    vol = 0.42f;
                    break;
                case UiSound.Click:
                    clip = catalog.UiClick;
                    vol = 0.72f;
                    break;
                case UiSound.Confirm:
                    clip = catalog.UiConfirm;
                    vol = 0.85f;
                    break;
                case UiSound.Back:
                    clip = catalog.UiBack;
                    vol = 0.75f;
                    break;
            }

            if (clip == null) return;
            sfxSource.pitch = 1f;
            sfxSource.PlayOneShot(clip, vol * GameSettings.Sfx);
        }

        public void PlaySting(bool won)
        {
            if (catalog == null || sfxSource == null) return;
            AudioClip clip = won ? catalog.StingWin : catalog.StingLose;
            if (clip == null) return;

            if (duckRoutine != null) StopCoroutine(duckRoutine);
            duckRoutine = StartCoroutine(DuckMusicRoutine(2.2f));
            sfxSource.pitch = 1f;
            sfxSource.PlayOneShot(clip, 0.95f * GameSettings.Sfx);
        }

        AudioSource ActiveMusicSource() => usingA ? musicSourceA : musicSourceB;
        AudioSource InactiveMusicSource() => usingA ? musicSourceB : musicSourceA;

        void CrossfadeMusic(AudioClip nextClip, float duration)
        {
            if (musicFadeRoutine != null) StopCoroutine(musicFadeRoutine);
            musicFadeRoutine = StartCoroutine(CrossfadeRoutine(nextClip, Mathf.Max(0.05f, duration)));
        }

        IEnumerator CrossfadeRoutine(AudioClip nextClip, float duration)
        {
            AudioSource from = ActiveMusicSource();
            AudioSource to = InactiveMusicSource();
            usingA = !usingA;

            float startFromVol = from.volume;
            if (nextClip != null)
            {
                to.clip = nextClip;
                to.volume = 0f;
                to.Play();
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float targetMusic = GameSettings.Music * musicDuck;
                from.volume = Mathf.Lerp(startFromVol, 0f, t);
                if (nextClip != null) to.volume = Mathf.Lerp(0f, targetMusic, t);
                yield return null;
            }

            from.volume = 0f;
            if (from.isPlaying) from.Stop();
            if (nextClip != null) to.volume = GameSettings.Music * musicDuck;
            musicFadeRoutine = null;
        }

        IEnumerator DuckMusicRoutine(float holdSeconds)
        {
            musicDuck = 0.25f;
            ApplyVolumes();
            float elapsed = 0f;
            while (elapsed < holdSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            float recover = 0.9f;
            float r = 0f;
            while (r < recover)
            {
                r += Time.unscaledDeltaTime;
                musicDuck = Mathf.Lerp(0.25f, 1f, Mathf.Clamp01(r / recover));
                ApplyVolumes();
                yield return null;
            }

            musicDuck = 1f;
            ApplyVolumes();
            duckRoutine = null;
        }

        void ApplyVolumes()
        {
            float targetMusic = GameSettings.Music * musicDuck;
            if (musicFadeRoutine == null)
            {
                AudioSource active = ActiveMusicSource();
                if (active != null && active.isPlaying) active.volume = targetMusic;
            }

            if (alarmSource != null && alarmSource.isPlaying)
                alarmSource.volume = GameSettings.Sfx * 0.62f;
        }
    }
}
