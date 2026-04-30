using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Orchestrates all 3 reels of the slot machine.
/// Handles staggered spin starts/stops for a realistic cascade effect,
/// determines final symbols via RNG, and reports results to GameManager.
/// </summary>
public class SlotMachine : MonoBehaviour
{
    [Header("Reel References")]
    [Tooltip("The three Reel components, left to right")]
    [SerializeField] private Reel[] reels = new Reel[3];

    [Header("Symbol Database")]
    [Tooltip("Reference to the SymbolDatabase ScriptableObject")]
    [SerializeField] private SymbolDatabase symbolDatabase;

    [Header("Timing Settings")]
    [Tooltip("Delay between starting each reel (staggered start)")]
    [SerializeField] private float reelStartDelay = 0.15f;

    [Tooltip("Minimum spin duration before reels can stop")]
    [SerializeField] private float minimumSpinDuration = 1.5f;

    [Tooltip("Delay between stopping each reel (cascade stop)")]
    [SerializeField] private float reelStopDelay = 0.4f;

    /// <summary>
    /// Event fired when all reels have stopped, passing the 3 final symbols.
    /// GameManager subscribes to this to trigger payout evaluation.
    /// </summary>
    public event Action<SymbolData[]> OnSpinComplete;

    /// <summary>
    /// Event fired when a single reel stops, for per-reel sound effects.
    /// </summary>
    public event Action<int> OnReelStopped;

    // Tracks whether a spin is currently in progress
    private bool _isSpinning = false;

    /// <summary>
    /// Whether the machine is currently in a spin cycle.
    /// </summary>
    public bool IsSpinning => _isSpinning;

    private void Awake()
    {
        // Initialize all reels with the symbol database reference
        foreach (var reel in reels)
        {
            reel.Initialize(symbolDatabase);
        }
    }

    /// <summary>
    /// Starts a spin cycle. Reels start with staggered delays for visual appeal.
    /// After minimum spin duration, reels stop in sequence landing on RNG results.
    /// </summary>
    public void Spin()
    {
        if (_isSpinning) return;
        _isSpinning = true;
        StartCoroutine(SpinSequence());
    }

    /// <summary>
    /// Master coroutine controlling the complete spin lifecycle:
    /// 1. Start reels with staggered delays
    /// 2. Wait minimum duration
    /// 3. Determine RNG outcomes
    /// 4. Stop reels sequentially landing on outcomes
    /// 5. Fire completion event
    /// </summary>
    private IEnumerator SpinSequence()
    {
        // --- Phase 1: Start all reels with stagger ---
        for (int i = 0; i < reels.Length; i++)
        {
            reels[i].StartSpin();
            if (i < reels.Length - 1)
            {
                yield return new WaitForSeconds(reelStartDelay);
            }
        }

        // --- Phase 2: Let reels spin for minimum duration ---
        yield return new WaitForSeconds(minimumSpinDuration);

        // --- Phase 3: Determine final outcomes using RNG ---
        SymbolData[] results = new SymbolData[reels.Length];
        for (int i = 0; i < results.Length; i++)
        {
            results[i] = symbolDatabase.GetRandomSymbol();
        }

        // --- Phase 4: Stop reels sequentially with cascade delay ---
        for (int i = 0; i < reels.Length; i++)
        {
            reels[i].StopSpin(results[i]);
            yield return new WaitForSeconds(reelStopDelay);

            // Wait for this reel to fully finish its stop animation
            while (reels[i].IsSpinning)
            {
                yield return null;
            }

            // Notify that this reel has stopped (for sound effects)
            OnReelStopped?.Invoke(i);
        }

        // --- Phase 5: All reels stopped — report results ---
        _isSpinning = false;
        OnSpinComplete?.Invoke(results);
    }
}
