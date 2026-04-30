using UnityEngine;

/// <summary>
/// Master game controller implementing the Singleton pattern.
/// Manages game state, player balance, bet amounts, and orchestrates
/// the spin → evaluate → payout flow.
/// 
/// Game States:
/// - Idle       : Waiting for player to spin
/// - Spinning   : Reels are in motion
/// - Evaluating : Checking results and calculating payout
/// - ShowingWin : Displaying win animation/popup
/// </summary>
public class GameManager : MonoBehaviour
{
    // ─── Singleton ────────────────────────────────────────────────
    public static GameManager Instance { get; private set; }

    // ─── Game State Enum ──────────────────────────────────────────
    public enum GameState { Idle, Spinning, Evaluating, ShowingWin }

    [Header("References")]
    [SerializeField] private SlotMachine slotMachine;
    [SerializeField] private PayoutManager payoutManager;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private AudioManager audioManager;

    [Header("Starting Values")]
    [Tooltip("Initial credits the player starts with")]
    [SerializeField] private int startingBalance = 1000;

    [Header("Bet Configuration")]
    [Tooltip("Available bet amounts the player can choose from")]
    [SerializeField] private int[] betOptions = { 10, 25, 50, 100 };

    // ─── Runtime State ────────────────────────────────────────────
    private int _currentBalance;
    private int _currentBetIndex = 0;
    private GameState _currentState = GameState.Idle;

    /// <summary>Current player balance in credits</summary>
    public int CurrentBalance => _currentBalance;

    /// <summary>Currently selected bet amount</summary>
    public int CurrentBet => betOptions[_currentBetIndex];

    /// <summary>Current game state</summary>
    public GameState CurrentState => _currentState;

    // ───────────────────────────────────────────────────────────────
    // Lifecycle
    // ───────────────────────────────────────────────────────────────

    private void Awake()
    {
        // Singleton enforcement
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // Initialize balance and UI
        _currentBalance = startingBalance;
        uiManager.UpdateBalance(_currentBalance);
        uiManager.UpdateBet(CurrentBet);
        uiManager.SetSpinButtonInteractable(true);

        // Subscribe to slot machine events
        slotMachine.OnSpinComplete += HandleSpinComplete;
        slotMachine.OnReelStopped += HandleReelStopped;
    }

    private void OnDestroy()
    {
        // Clean up event subscriptions
        if (slotMachine != null)
        {
            slotMachine.OnSpinComplete -= HandleSpinComplete;
            slotMachine.OnReelStopped -= HandleReelStopped;
        }
    }

    // ───────────────────────────────────────────────────────────────
    // Public Actions (called by UI buttons)
    // ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Called when the player presses the Spin button or pulls the lever.
    /// Validates bet, deducts from balance, and starts the spin.
    /// </summary>
    public void OnSpinPressed()
    {
        // Only allow spin when idle
        if (_currentState != GameState.Idle) return;

        // Check if player has enough balance
        if (_currentBalance < CurrentBet)
        {
            Debug.Log("[GameManager] Insufficient balance!");
            uiManager.ShowMessage("Not enough credits!");
            return;
        }

        // Deduct bet from balance
        _currentBalance -= CurrentBet;
        uiManager.UpdateBalance(_currentBalance);
        uiManager.SetSpinButtonInteractable(false);
        uiManager.HideWinDisplay();

        // Transition to spinning state and start reels
        _currentState = GameState.Spinning;

        // Play spin sound
        if (audioManager != null)
        {
            audioManager.PlaySpinSound();
        }

        slotMachine.Spin();
    }

    /// <summary>
    /// Cycles to the next higher bet amount.
    /// Wraps around to the first option after the last.
    /// </summary>
    public void OnIncreaseBet()
    {
        if (_currentState != GameState.Idle) return;

        _currentBetIndex = (_currentBetIndex + 1) % betOptions.Length;
        uiManager.UpdateBet(CurrentBet);
    }

    /// <summary>
    /// Cycles to the next lower bet amount.
    /// Wraps around to the last option before the first.
    /// </summary>
    public void OnDecreaseBet()
    {
        if (_currentState != GameState.Idle) return;

        _currentBetIndex--;
        if (_currentBetIndex < 0)
            _currentBetIndex = betOptions.Length - 1;
        uiManager.UpdateBet(CurrentBet);
    }

    /// <summary>
    /// Called by UIManager when the win display is dismissed.
    /// Returns the game to idle state.
    /// </summary>
    public void OnWinDismissed()
    {
        _currentState = GameState.Idle;
        uiManager.SetSpinButtonInteractable(true);
    }

    // ───────────────────────────────────────────────────────────────
    // Event Handlers
    // ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Handles the slot machine's OnSpinComplete event.
    /// Evaluates the result and processes the payout.
    /// </summary>
    private void HandleSpinComplete(SymbolData[] results)
    {
        _currentState = GameState.Evaluating;

        // Evaluate the spin result
        PayoutManager.PayoutResult payout = payoutManager.EvaluateResult(results, CurrentBet);

        if (payout.isWin)
        {
            // Add winnings to balance
            _currentBalance += payout.winAmount;
            uiManager.UpdateBalance(_currentBalance);

            // Play appropriate win sound
            if (audioManager != null)
            {
                if (payout.isJackpot)
                    audioManager.PlayBigWinSound();
                else
                    audioManager.PlayWinSound();
            }

            // Show win display
            _currentState = GameState.ShowingWin;
            uiManager.ShowWinDisplay(payout.winAmount, payout.isJackpot);
        }
        else
        {
            // No win — return to idle
            _currentState = GameState.Idle;
            uiManager.SetSpinButtonInteractable(true);

            // Check for game over (no credits left to bet)
            if (_currentBalance < betOptions[0])
            {
                uiManager.ShowGameOver();
            }
        }
    }

    /// <summary>
    /// Handles individual reel stop events for audio feedback.
    /// </summary>
    private void HandleReelStopped(int reelIndex)
    {
        if (audioManager != null)
        {
            audioManager.PlayReelStopSound();
        }
    }

    /// <summary>
    /// Resets the game to initial state (called from Game Over screen).
    /// </summary>
    public void ResetGame()
    {
        _currentBalance = startingBalance;
        _currentBetIndex = 0;
        _currentState = GameState.Idle;
        uiManager.UpdateBalance(_currentBalance);
        uiManager.UpdateBet(CurrentBet);
        uiManager.SetSpinButtonInteractable(true);
        uiManager.HideWinDisplay();
        uiManager.HideGameOver();
    }
}
