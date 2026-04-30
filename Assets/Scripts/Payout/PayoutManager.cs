using UnityEngine;

/// <summary>
/// Evaluates spin results and calculates payout amounts.
/// 
/// Win Conditions (3 reels × 1 row):
/// - All 3 symbols match  → Full payout (symbol's payoutMultiplier × bet)
/// - Any 2 symbols match  → Small payout (2 × bet)
/// - No matches           → No payout (loss)
/// </summary>
public class PayoutManager : MonoBehaviour
{
    [Header("Partial Win Settings")]
    [Tooltip("Payout multiplier when 2 out of 3 symbols match")]
    [SerializeField] private int twoMatchMultiplier = 2;

    /// <summary>
    /// Stores the result of a payout evaluation.
    /// </summary>
    public struct PayoutResult
    {
        /// <summary>Total credits won</summary>
        public int winAmount;

        /// <summary>True if all 3 symbols matched</summary>
        public bool isJackpot;

        /// <summary>True if exactly 2 symbols matched</summary>
        public bool isPartialWin;

        /// <summary>True if any win occurred</summary>
        public bool isWin;

        /// <summary>The matching symbol (null if no win)</summary>
        public SymbolData matchingSymbol;
    }

    /// <summary>
    /// Evaluates the spin result and calculates the payout.
    /// 
    /// Logic:
    /// 1. Check if all 3 symbols are identical → Jackpot win
    /// 2. Check if any 2 of 3 match → Partial win
    /// 3. Otherwise → No win
    /// </summary>
    /// <param name="results">Array of 3 SymbolData from the reels</param>
    /// <param name="betAmount">The player's current bet</param>
    /// <returns>PayoutResult with win details</returns>
    public PayoutResult EvaluateResult(SymbolData[] results, int betAmount)
    {
        PayoutResult payout = new PayoutResult();

        // Validate input
        if (results == null || results.Length != 3)
        {
            Debug.LogError("[PayoutManager] Invalid results array. Expected 3 symbols.");
            return payout;
        }

        // --- Check for 3-of-a-kind (Jackpot) ---
        if (results[0] == results[1] && results[1] == results[2])
        {
            payout.isJackpot = true;
            payout.isWin = true;
            payout.matchingSymbol = results[0];
            payout.winAmount = results[0].payoutMultiplier * betAmount;

            Debug.Log($"[PayoutManager] JACKPOT! 3x {results[0].symbolName} " +
                      $"= {payout.winAmount} credits (×{results[0].payoutMultiplier})");
            return payout;
        }

        // --- Check for 2-of-a-kind (Partial Win) ---
        // Compare each pair: (0,1), (1,2), (0,2)
        if (results[0] == results[1])
        {
            payout.isPartialWin = true;
            payout.isWin = true;
            payout.matchingSymbol = results[0];
        }
        else if (results[1] == results[2])
        {
            payout.isPartialWin = true;
            payout.isWin = true;
            payout.matchingSymbol = results[1];
        }
        else if (results[0] == results[2])
        {
            payout.isPartialWin = true;
            payout.isWin = true;
            payout.matchingSymbol = results[0];
        }

        if (payout.isPartialWin)
        {
            payout.winAmount = twoMatchMultiplier * betAmount;
            Debug.Log($"[PayoutManager] Partial win! 2x {payout.matchingSymbol.symbolName} " +
                      $"= {payout.winAmount} credits");
        }
        else
        {
            Debug.Log("[PayoutManager] No win.");
        }

        return payout;
    }
}
