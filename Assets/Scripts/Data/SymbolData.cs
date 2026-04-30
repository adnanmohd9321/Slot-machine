using UnityEngine;

/// <summary>
/// ScriptableObject defining a single slot symbol.
/// Create instances via Assets > Create > SlotGame > Symbol Data.
/// Each symbol has a sprite, payout multiplier, and probability weight.
/// </summary>
[CreateAssetMenu(fileName = "NewSymbol", menuName = "SlotGame/Symbol Data")]
public class SymbolData : ScriptableObject
{
    [Tooltip("Display name of this symbol (e.g., Cherry, Bell, BAR, Seven)")]
    public string symbolName;

    [Tooltip("Sprite displayed on the reel for this symbol")]
    public Sprite symbolSprite;

    [Tooltip("Payout multiplier when all 3 reels match this symbol (multiplied by bet)")]
    public int payoutMultiplier = 5;

    [Tooltip("Probability weight — higher values make this symbol appear more often")]
    [Range(1, 100)]
    public float weight = 25f;
}
