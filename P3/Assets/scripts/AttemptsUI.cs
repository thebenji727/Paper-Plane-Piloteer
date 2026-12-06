using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Displays how many chances / shots the player has left.
/// Attach to any GameObject and assign a TMP_Text or legacy Text.
/// Automatically finds GameOverScreen and stays in sync with its fail counter.
/// Compatible with Unity 2022.3+.
/// </summary>
public class AttemptsUI : MonoBehaviour
{
    [Header("UI")]
    [Tooltip("TextMeshPro text to update (preferred)")]
    public TMP_Text tmpText;

    [Tooltip("Legacy UI Text (used only if TMP is not assigned)")]
    public Text legacyText;

    [Header("Display")]
    [Tooltip("Format string. {0} = remaining chances")]
    public string format = "Chances: {0}";

    [Tooltip("Optional: change color when low on chances")]
    public bool colorWhenLow = true;
    public int lowThreshold = 1;
    public Color normalColor = Color.white;
    public Color lowColor = new Color(1f, 0.4f, 0.4f);

    [Header("Source")]
    [Tooltip("Leave empty to auto-find GameOverScreen")]
    public GameOverScreen gameOverScreen;

    void Start()
    {
        if (gameOverScreen == null)
            gameOverScreen = FindObjectOfType<GameOverScreen>();

        if (gameOverScreen == null)
            Debug.LogWarning("[AttemptsUI] No GameOverScreen found in the scene.", this);

        Refresh();
    }

    void Update()
    {
        Refresh();
    }

    void Refresh()
    {
        if (gameOverScreen == null)
        {
            SetText("—");
            return;
        }

        int remaining = gameOverScreen.RemainingChances;
        SetText(string.Format(format, remaining));

        if (colorWhenLow)
        {
            Color c = remaining <= lowThreshold ? lowColor : normalColor;
            SetColor(c);
        }
    }

    void SetText(string value)
    {
        if (tmpText != null)
            tmpText.text = value;
        else if (legacyText != null)
            legacyText.text = value;
    }

    void SetColor(Color c)
    {
        if (tmpText != null)
            tmpText.color = c;
        else if (legacyText != null)
            legacyText.color = c;
    }
}
