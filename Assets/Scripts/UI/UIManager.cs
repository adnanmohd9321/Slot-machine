using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Manages all UI elements: balance display, bet controls, spin button,
/// win popups, and game over screen. Handles animations for win displays.
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("Balance & Bet Display")]
    [Tooltip("Text showing the player's current credit balance")]
    [SerializeField] private TextMeshProUGUI balanceText;

    [Tooltip("Text showing the current bet amount")]
    [SerializeField] private TextMeshProUGUI betText;

    [Header("Spin Button")]
    [Tooltip("The main spin button")]
    [SerializeField] private Button spinButton;

    [Header("Bet Adjustment Buttons")]
    [Tooltip("Button to increase bet")]
    [SerializeField] private Button increaseBetButton;

    [Tooltip("Button to decrease bet")]
    [SerializeField] private Button decreaseBetButton;

    [Header("Win Display")]
    [Tooltip("Parent panel for win popup (popup.png background)")]
    [SerializeField] private GameObject winPopupPanel;

    [Tooltip("Text displaying the win amount")]
    [SerializeField] private TextMeshProUGUI winAmountText;

    [Tooltip("Text displaying 'JACKPOT!' or 'YOU WIN!'")]
    [SerializeField] private TextMeshProUGUI winTitleText;

    [Tooltip("Button to dismiss the win popup")]
    [SerializeField] private Button winDismissButton;

    [Header("Game Over")]
    [Tooltip("Game over popup panel")]
    [SerializeField] private GameObject gameOverPanel;

    [Tooltip("Button to restart the game")]
    [SerializeField] private Button restartButton;

    [Header("Message Display")]
    [Tooltip("Temporary message text (e.g., 'Not enough credits!')")]
    [SerializeField] private TextMeshProUGUI messageText;

    [Header("Animation Settings")]
    [Tooltip("Duration of the win amount counting animation")]
    [SerializeField] private float countAnimationDuration = 1.5f;

    [Tooltip("Scale punch amount for win popup entrance")]
    [SerializeField] private float winPopupPunchScale = 0.15f;

    private void Start()
    {
        // Wire up button click events
        if (spinButton != null)
            spinButton.onClick.AddListener(OnSpinClicked);

        if (increaseBetButton != null)
            increaseBetButton.onClick.AddListener(OnIncreaseBetClicked);

        if (decreaseBetButton != null)
            decreaseBetButton.onClick.AddListener(OnDecreaseBetClicked);

        if (winDismissButton != null)
            winDismissButton.onClick.AddListener(OnWinDismissed);

        if (restartButton != null)
            restartButton.onClick.AddListener(OnRestartClicked);

        // Hide popups initially
        HideWinDisplay();
        HideGameOver();
        HideMessage();
    }

    // ───────────────────────────────────────────────────────────────
    // Public UI Update Methods
    // ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Updates the balance display with the current credit amount.
    /// </summary>
    public void UpdateBalance(int balance)
    {
        if (balanceText != null)
            balanceText.text = balance.ToString("N0");
    }

    /// <summary>
    /// Updates the bet display with the current bet amount.
    /// </summary>
    public void UpdateBet(int bet)
    {
        if (betText != null)
            betText.text = bet.ToString("N0");
    }

    /// <summary>
    /// Enables or disables the spin button.
    /// </summary>
    public void SetSpinButtonInteractable(bool interactable)
    {
        if (spinButton != null)
            spinButton.interactable = interactable;
    }

    /// <summary>
    /// Shows the win popup with amount and jackpot indicator.
    /// Includes a counting animation for the win amount.
    /// </summary>
    public void ShowWinDisplay(int amount, bool isJackpot)
    {
        if (winPopupPanel != null)
        {
            winPopupPanel.SetActive(true);

            // Set title based on win type
            if (winTitleText != null)
                winTitleText.text = isJackpot ? "JACKPOT!" : "YOU WIN!";

            // Animate the win amount counting up from 0
            StartCoroutine(AnimateWinAmount(amount));

            // Scale punch animation for popup entrance
            StartCoroutine(PunchScaleAnimation(winPopupPanel.transform));
        }
    }

    /// <summary>
    /// Hides the win popup.
    /// </summary>
    public void HideWinDisplay()
    {
        if (winPopupPanel != null)
            winPopupPanel.SetActive(false);
    }

    /// <summary>
    /// Shows the game over panel when the player runs out of credits.
    /// </summary>
    public void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    /// <summary>
    /// Hides the game over panel.
    /// </summary>
    public void HideGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    /// <summary>
    /// Shows a temporary message that fades out after a delay.
    /// </summary>
    public void ShowMessage(string message)
    {
        if (messageText != null)
        {
            messageText.text = message;
            messageText.gameObject.SetActive(true);
            StopCoroutine(nameof(FadeMessage));
            StartCoroutine(FadeMessage());
        }
    }

    /// <summary>
    /// Hides the message text immediately.
    /// </summary>
    public void HideMessage()
    {
        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }

    // ───────────────────────────────────────────────────────────────
    // Button Event Handlers
    // ───────────────────────────────────────────────────────────────

    private void OnSpinClicked()
    {
        GameManager.Instance.OnSpinPressed();
    }

    private void OnIncreaseBetClicked()
    {
        GameManager.Instance.OnIncreaseBet();
    }

    private void OnDecreaseBetClicked()
    {
        GameManager.Instance.OnDecreaseBet();
    }

    private void OnWinDismissed()
    {
        HideWinDisplay();
        GameManager.Instance.OnWinDismissed();
    }

    private void OnRestartClicked()
    {
        GameManager.Instance.ResetGame();
    }

    // ───────────────────────────────────────────────────────────────
    // Animations
    // ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Animates the win amount text counting up from 0 to the final amount.
    /// Creates an exciting reveal of the winnings.
    /// </summary>
    private IEnumerator AnimateWinAmount(int targetAmount)
    {
        float elapsed = 0f;
        int displayedAmount = 0;

        while (elapsed < countAnimationDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / countAnimationDuration);

            // Ease-out curve for the counting
            float easedT = 1f - Mathf.Pow(1f - t, 3f);
            displayedAmount = Mathf.RoundToInt(easedT * targetAmount);

            if (winAmountText != null)
                winAmountText.text = "+" + displayedAmount.ToString("N0");

            yield return null;
        }

        // Ensure final value is exact
        if (winAmountText != null)
            winAmountText.text = "+" + targetAmount.ToString("N0");
    }

    /// <summary>
    /// Simple scale punch animation — grows slightly then shrinks back.
    /// Used for popup entrance to make it feel dynamic.
    /// </summary>
    private IEnumerator PunchScaleAnimation(Transform target)
    {
        Vector3 originalScale = Vector3.one;
        Vector3 punchedScale = originalScale * (1f + winPopupPunchScale);
        float duration = 0.3f;
        float elapsed = 0f;

        // Scale up
        while (elapsed < duration * 0.4f)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / (duration * 0.4f));
            target.localScale = Vector3.Lerp(originalScale, punchedScale, t);
            yield return null;
        }

        // Scale back to normal
        elapsed = 0f;
        while (elapsed < duration * 0.6f)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / (duration * 0.6f));
            // Use elastic ease for bounce feel
            float ease = 1f - Mathf.Cos(t * Mathf.PI * 0.5f);
            target.localScale = Vector3.Lerp(punchedScale, originalScale, ease);
            yield return null;
        }

        target.localScale = originalScale;
    }

    /// <summary>
    /// Fades out the message text after a short display duration.
    /// </summary>
    private IEnumerator FadeMessage()
    {
        yield return new WaitForSeconds(2f);

        if (messageText != null)
        {
            float elapsed = 0f;
            Color originalColor = messageText.color;

            while (elapsed < 0.5f)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(1f, 0f, elapsed / 0.5f);
                messageText.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
                yield return null;
            }

            messageText.gameObject.SetActive(false);
            messageText.color = originalColor; // Reset for next use
        }
    }
}
