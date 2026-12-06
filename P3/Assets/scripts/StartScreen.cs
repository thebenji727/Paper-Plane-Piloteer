using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Main start / title screen.
/// Player must click Start before the plane selection panel appears.
/// Compatible with Unity 2022.3+.
/// </summary>
public class StartScreen : MonoBehaviour
{
    [Header("UI")]
    [Tooltip("The full-screen start panel (should start Active)")]
    public GameObject startPanel;

    [Tooltip("Optional title text (TMP or legacy)")]
    public TMPro.TMP_Text titleText;
    public Text legacyTitleText;

    [Header("References")]
    [Tooltip("The PlaneSelector that manages plane buttons")]
    public PlaneSelector planeSelector;

    [Tooltip("Optional: GameOverScreen so we can hide it if needed")]
    public GameOverScreen gameOverScreen;

    void Start()
    {
        if (startPanel != null)
            startPanel.SetActive(true);

        // Make sure plane selection is hidden at the very beginning
        if (planeSelector != null && planeSelector.selectionPanel != null)
            planeSelector.selectionPanel.SetActive(false);

        if (titleText != null && string.IsNullOrEmpty(titleText.text))
            titleText.text = "PARCEL PLANE";

        if (legacyTitleText != null && string.IsNullOrEmpty(legacyTitleText.text))
            legacyTitleText.text = "PARCEL PLANE";

        // Pause until the player starts
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Wire this to the Start button's OnClick event.
    /// </summary>
    public void OnStartClicked()
    {
        if (startPanel != null)
            startPanel.SetActive(false);

        // Hide game over if it was showing
        if (gameOverScreen != null)
            gameOverScreen.Hide();

        // Open the plane selection options
        if (planeSelector != null)
        {
            planeSelector.ShowPanel();
        }
        else
        {
            Debug.LogWarning("[StartScreen] No PlaneSelector assigned!");
            Time.timeScale = 1f;
        }
    }

    /// <summary>
    /// Call this from Game Over or Victory "Back to Menu" if you want to return here.
    /// </summary>
    public void Show()
    {
        if (startPanel != null)
            startPanel.SetActive(true);

        if (planeSelector != null && planeSelector.selectionPanel != null)
            planeSelector.selectionPanel.SetActive(false);

        Time.timeScale = 0f;
    }
}
