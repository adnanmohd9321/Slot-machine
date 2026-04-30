using UnityEngine;

/// <summary>
/// Central registry of all slot symbols. Provides weighted random selection
/// to ensure fair and unpredictable outcomes using proper RNG.
/// Create one instance via Assets > Create > SlotGame > Symbol Database.
/// </summary>
[CreateAssetMenu(fileName = "SymbolDatabase", menuName = "SlotGame/Symbol Database")]
public class SymbolDatabase : ScriptableObject
{
    [Tooltip("Array of all available slot symbols")]
    public SymbolData[] symbols;

    // Cached total weight for efficient random selection
    private float _cachedTotalWeight = -1f;

    /// <summary>
    /// Calculates and caches the total weight across all symbols.
    /// Used as the upper bound for weighted random selection.
    /// </summary>
    private float TotalWeight
    {
        get
        {
            if (_cachedTotalWeight < 0f)
            {
                _cachedTotalWeight = 0f;
                foreach (var symbol in symbols)
                {
                    _cachedTotalWeight += symbol.weight;
                }
            }
            return _cachedTotalWeight;
        }
    }

    /// <summary>
    /// Returns a random symbol using weighted probability distribution.
    /// Symbols with higher weight values appear more frequently,
    /// ensuring proper RNG fairness while allowing tunable odds.
    /// 
    /// Algorithm: Cumulative weight selection
    /// 1. Generate random value in [0, totalWeight)
    /// 2. Walk through symbols accumulating weights
    /// 3. Return the symbol where cumulative weight exceeds the random value
    /// </summary>
    public SymbolData GetRandomSymbol()
    {
        float randomValue = Random.Range(0f, TotalWeight);
        float cumulativeWeight = 0f;

        foreach (var symbol in symbols)
        {
            cumulativeWeight += symbol.weight;
            if (randomValue <= cumulativeWeight)
            {
                return symbol;
            }
        }

        // Fallback — should never reach here if weights are valid
        return symbols[symbols.Length - 1];
    }

    /// <summary>
    /// Invalidate cached weight when symbols change at runtime.
    /// </summary>
    public void InvalidateCache()
    {
        _cachedTotalWeight = -1f;
    }
}
