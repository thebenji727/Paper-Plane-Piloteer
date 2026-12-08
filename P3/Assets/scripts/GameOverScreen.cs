using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Tracks failed delivery attempts and shows a Game Over screen after a set number of misses.
/// Automatically detects when a launched plane settles without a successful delivery.
/// After each miss (while tries remain) it returns the camera to the slingshot so the player can throw again.
/// Compatible with Unity 2022.3+.
/// </summary>
public class GameOverScreen : MonoBehaviour
{
    [Header("UI")]
    [Tooltip("The Game Over panel (should start inactive)")]
    public GameObject gameOverPanel;

    [Tooltip("Optional title text that will flash")]
    public TMP_Text titleText;
    public Text legacyTitleText;

    [Tooltip("Optional message text (e.g. number of fails)")]
    public TMP_Text messageText;
    public Text legacyMessageText;

    [Header("Settings")]
    [Tooltip("How many failed attempts before Game Over")]
    public int maxFailedAttempts = 3;

    [Tooltip("Plane is considered 'settled' (failed) when speed stays below this")]
    public float settleSpeedThreshold = 0.6f;

    [Tooltip("How long the plane must be slow before counting as a miss")]
    public float settleTimeRequired = 1.5f;

    [Tooltip("Speed a plane must exceed at least once before we start watching it for a miss (prevents the idle slingshot plane from counting as a fail)")]
    public float launchSpeedThreshold = 2.5f;

    [Tooltip("How many times the title flashes when Game Over appears")]
    public int flashCount = 6;

    [Tooltip("Seconds between flash toggles")]
    public float flashInterval = 0.12f;

    [Header("Camera Return After Miss")]
    [Tooltip("Seconds to wait after the plane settles before returning the camera")]
    public float cameraReturnDelay = 1.2f;

    [Header("References")]
    public ResetBoard resetBoard;
    public RandomizeDeliveryZone zoneRandomizer;
    public StartScreen startScreen;
    public PlaneSelector planeSelector;

    private int failedAttempts;
    private readonly HashSet<PaperPlaneController> trackedPlanes = new HashSet<PaperPlaneController>();
    private readonly Dictionary<PaperPlaneController, float> slowTimers = new Dictionary<PaperPlaneController, float>();
    private readonly HashSet<PaperPlaneController> resolvedPlanes = new HashSet<PaperPlaneController>();
    private readonly HashSet<PaperPlaneController> launchedPlanes = new HashSet<PaperPlaneController>();

    private bool gameOverShown;

    /// <summary>
    /// How many chances the player has left (maxFailedAttempts - failedAttempts).
    /// Used by AttemptsUI.
    /// </summary>
    public int RemainingChances => Mathf.Max(0, maxFailedAttempts - failedAttempts);

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        // Auto-find common references
        if (resetBoard == null) resetBoard = FindObjectOfType<ResetBoard>();
        if (zoneRandomizer == null) zoneRandomizer = FindObjectOfType<RandomizeDeliveryZone>();
        if (startScreen == null) startScreen = FindObjectOfType<StartScreen>();
        if (planeSelector == null) planeSelector = FindObjectOfType<PlaneSelector>();

        // Listen for successful deliveries so we can reset the fail counter
        var targets = FindObjectsOfType<DeliveryTarget>();
        foreach (var target in targets)
            target.onDelivery.AddListener(OnSuccessfulDelivery);

        UpdateMessage();
    }

    void Update()
    {
        if (gameOverShown) return;

        // Discover newly launched planes
        var currentPlanes = FindObjectsOfType<PaperPlaneController>();
        foreach (var plane in currentPlanes)
        {
            if (plane != null && !trackedPlanes.Contains(plane))
            {
                trackedPlanes.Add(plane);
                slowTimers[plane] = 0f;
            }
        }

        // Evaluate tracked planes
        var toRemove = new List<PaperPlaneController>();
        foreach (var plane in trackedPlanes)
        {
            if (plane == null)
            {
                toRemove.Add(plane);
                continue;
            }

            if (resolvedPlanes.Contains(plane)) continue;

            Rigidbody rb = plane.GetComponent<Rigidbody>();
            if (rb == null) continue;

            float speed = rb.velocity.magnitude;

            // Only start watching for a settle/miss after the plane has actually been launched
            if (!launchedPlanes.Contains(plane))
            {
                if (speed >= launchSpeedThreshold)
                {
                    launchedPlanes.Add(plane);
                    slowTimers[plane] = 0f;
                }
                else
                {
                    // Still sitting on the slingshot — ignore
                    continue;
                }
            }

            if (speed < settleSpeedThreshold)
            {
                slowTimers[plane] += Time.deltaTime;
                if (slowTimers[plane] >= settleTimeRequired)
                {
                    RegisterFailure(plane);
                    resolvedPlanes.Add(plane);
                }
            }
            else
            {
                slowTimers[plane] = 0f;
            }
        }

        foreach (var p in toRemove)
        {
            trackedPlanes.Remove(p);
            slowTimers.Remove(p);
            launchedPlanes.Remove(p);
        }
    }

    void OnSuccessfulDelivery(int score)
    {
        failedAttempts = 0;
        UpdateMessage();

        // Mark currently tracked planes as resolved so they don't count as fails later
        foreach (var plane in trackedPlanes)
            if (plane != null)
                resolvedPlanes.Add(plane);
    }

    void RegisterFailure(PaperPlaneController plane)
    {
        if (gameOverShown) return;

        failedAttempts++;
        UpdateMessage();

        Debug.Log($"[GameOverScreen] Failed attempt {failedAttempts}/{maxFailedAttempts}");

        if (failedAttempts >= maxFailedAttempts)
        {
            ShowGameOver();
        }
        else
        {
            // Still have tries left — return camera so player can throw again
            StartCoroutine(ReturnCameraAfterDelay(plane));
        }
    }

    IEnumerator ReturnCameraAfterDelay(PaperPlaneController plane)
    {
        yield return new WaitForSeconds(cameraReturnDelay);

        if (gameOverShown) yield break;

        if (resetBoard != null)
        {
            // DoReset destroys the plane and returns the camera to the slingshot
            resetBoard.DoReset();
        }
        else
        {
            Debug.LogWarning("[GameOverScreen] No ResetBoard found — cannot auto-return camera.");
        }

        // Clean up tracking for the settled plane
        if (plane != null)
        {
            trackedPlanes.Remove(plane);
            slowTimers.Remove(plane);
            resolvedPlanes.Remove(plane);
            launchedPlanes.Remove(plane);
        }
    }

    void UpdateMessage()
    {
        string msg = $"Misses: {failedAttempts} / {maxFailedAttempts}";
        if (messageText != null) messageText.text = msg;
        if (legacyMessageText != null) legacyMessageText.text = msg;
    }

    void ShowGameOver()
    {
        gameOverShown = true;
        Time.timeScale = 0f; // Pause

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (titleText != null) titleText.text = "GAME OVER";
        if (legacyTitleText != null) legacyTitleText.text = "GAME OVER";

        StartCoroutine(FlashTitle());
    }

    IEnumerator FlashTitle()
    {
        for (int i = 0; i < flashCount; i++)
        {
            SetTitleVisible(i % 2 == 0);
            yield return new WaitForSecondsRealtime(flashInterval);
        }
        SetTitleVisible(true);
    }

    void SetTitleVisible(bool visible)
    {
        if (titleText != null) titleText.enabled = visible;
        if (legacyTitleText != null) legacyTitleText.enabled = visible;
    }

    public void Hide()
    {
        gameOverShown = false;
        failedAttempts = 0;
        UpdateMessage();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        trackedPlanes.Clear();
        slowTimers.Clear();
        resolvedPlanes.Clear();
        launchedPlanes.Clear();
    }

    /// <summary>
    /// Wire to "Try Again" button.
    /// </summary>
    public void TryAgain()
    {
        Hide();

        if (resetBoard != null)
            resetBoard.DoReset();

        if (zoneRandomizer != null)
            zoneRandomizer.Randomize();

        if (planeSelector != null)
            planeSelector.ShowPanel();
        else
            Time.timeScale = 1f;
    }

    /// <summary>
    /// Wire to "Main Menu" / "Back to Start" button.
    /// </summary>
    public void BackToStart()
    {
        Hide();

        if (resetBoard != null)
            resetBoard.DoReset();

        if (startScreen != null)
            startScreen.Show();
        else
            Time.timeScale = 1f;
    }

    /// <summary>
    /// Optional public method if you want to manually register a fail.
    /// </summary>
    public void ManualFail()
    {
        RegisterFailure(null);
    }
}
