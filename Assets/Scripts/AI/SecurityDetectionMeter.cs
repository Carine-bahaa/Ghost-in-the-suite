using System;
using UnityEngine;

/// <summary>
/// Owns the shared 0-100 detection resource. Vision sources report rates;
/// this component applies them once per frame and notifies UI/Mission systems.
/// </summary>
[DisallowMultipleComponent]
public sealed class SecurityDetectionMeter : MonoBehaviour
{
    private static SecurityDetectionMeter instance;

    [SerializeField] private PlayerState player;
    [SerializeField, Range(0f, 100f)] private float value;
    [SerializeField, Min(0f)] private float unseenDecayPerSecond = 5f;
    [SerializeField, Min(0f)] private float hiddenDecayPerSecond = 10f;

    private float reportedRateThisFrame;

    public float Value => value;
    public PlayerState Player => player;
    public event Action<float> MeterChanged;
    public event Action<PlayerState> Suspicious;
    public event Action<PlayerState> Caught;

    public static SecurityDetectionMeter GetOrCreate(PlayerState preferredPlayer = null)
    {
        if (instance == null)
        {
            instance = FindAnyObjectByType<SecurityDetectionMeter>();
        }

        if (instance == null)
        {
            GameObject meterObject = new GameObject("Security Detection Meter");
            instance = meterObject.AddComponent<SecurityDetectionMeter>();
        }

        if (preferredPlayer != null)
        {
            instance.player = preferredPlayer;
        }

        return instance;
    }

    public void SetPlayer(PlayerState target)
    {
        player = target;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
            return;
        }

        instance = this;
        if (player == null)
        {
            player = FindAnyObjectByType<PlayerState>();
        }
        value = Mathf.Clamp(value, 0f, 100f);
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    private void Update()
    {
        if (player == null)
        {
            player = FindAnyObjectByType<PlayerState>();
        }

        if (player == null || player.isCaught)
        {
            reportedRateThisFrame = 0f;
            return;
        }

        float previous = value;
        if (reportedRateThisFrame > 0f)
        {
            value = Mathf.Min(100f, value + reportedRateThisFrame * Time.deltaTime);
        }
        else
        {
            float decay = player.isHidden ? hiddenDecayPerSecond : unseenDecayPerSecond;
            value = Mathf.Max(0f, value - decay * Time.deltaTime);
        }
        reportedRateThisFrame = 0f;

        if (!Mathf.Approximately(previous, value))
        {
            MeterChanged?.Invoke(value);
        }

        if (previous < 40f && value >= 40f)
        {
            Suspicious?.Invoke(player);
            GuardAI.InvestigateNearest(player);
        }

        if (value >= 100f)
        {
            TriggerCaught();
        }
    }

    /// <summary>Report a visible source's rate in meter points per second.</summary>
    public void ReportDetection(float pointsPerSecond)
    {
        if (player == null || player.isCaught || player.isHidden || pointsPerSecond <= 0f)
        {
            return;
        }

        reportedRateThisFrame += pointsPerSecond;
    }

    /// <summary>Add a one-time penalty, such as entering an incorrect safe code.</summary>
    public void AddInstantDetection(float points)
    {
        if (player == null || player.isCaught || points <= 0f)
        {
            return;
        }

        float previous = value;
        value = Mathf.Clamp(value + points, 0f, 100f);
        MeterChanged?.Invoke(value);

        if (previous < 40f && value >= 40f)
        {
            Suspicious?.Invoke(player);
            GuardAI.InvestigateNearest(player);
        }

        if (value >= 100f)
        {
            TriggerCaught();
        }
    }

    public bool TriggerCaught()
    {
        if (player == null || player.isCaught)
        {
            return false;
        }

        player.isCaught = true;
        value = 0f;
        reportedRateThisFrame = 0f;
        MeterChanged?.Invoke(value);
        GuardAI.ReturnAllToPatrol();
        Caught?.Invoke(player);
        return true;
    }

    /// <summary>
    /// Mission should call this after decrementing a Chance and selecting the
    /// current zone's start point. Inventory is intentionally preserved.
    /// </summary>
    public void CompleteCaughtRespawn(Vector3 position, Quaternion rotation)
    {
        if (player == null)
        {
            return;
        }

        CharacterController characterController = player.GetComponent<CharacterController>();
        bool controllerWasEnabled = characterController != null && characterController.enabled;
        if (characterController != null)
        {
            characterController.enabled = false;
        }

        player.transform.SetPositionAndRotation(position, rotation);
        player.isCaught = false;
        player.isHidden = false;
        value = 0f;
        reportedRateThisFrame = 0f;

        Renderer[] renderers = player.GetComponentsInChildren<Renderer>(true);
        foreach (Renderer renderer in renderers)
        {
            renderer.enabled = true;
        }

        if (characterController != null)
        {
            characterController.enabled = controllerWasEnabled;
        }

        MeterChanged?.Invoke(value);
        GuardAI.ReturnAllToPatrol();
    }
}
