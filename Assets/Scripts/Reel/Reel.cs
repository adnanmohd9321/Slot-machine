using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls a single slot reel's spinning animation and symbol display.
/// Uses a 3-image strip (previous, current, next) that scrolls vertically
/// through a masked viewport, creating a smooth reel spinning effect.
/// 
/// Animation Phases:
/// 1. Accelerate  — Reel speeds up with ease-in curve
/// 2. Full Speed  — Constant high-speed scrolling with symbol recycling
/// 3. Decelerate  — Eases out and snaps to the RNG-determined final symbol
/// </summary>
public class Reel : MonoBehaviour
{
    [Header("Symbol Images (Top to Bottom in strip)")]
    [Tooltip("The symbol image positioned above the viewport")]
    [SerializeField] private Image prevSymbolImage;

    [Tooltip("The symbol image currently visible in the viewport")]
    [SerializeField] private Image currentSymbolImage;

    [Tooltip("The symbol image positioned below the viewport")]
    [SerializeField] private Image nextSymbolImage;

    [Header("Strip Transform")]
    [Tooltip("The RectTransform containing all 3 symbol images")]
    [SerializeField] private RectTransform stripTransform;

    [Header("Animation Settings")]
    [Tooltip("Height of each symbol cell in pixels")]
    [SerializeField] private float cellHeight = 150f;

    [Tooltip("Maximum spinning speed in pixels per second")]
    [SerializeField] private float maxSpinSpeed = 3000f;

    [Tooltip("Time in seconds to reach full speed")]
    [SerializeField] private float accelerationDuration = 0.3f;

    [Tooltip("Time in seconds to decelerate to stop")]
    [SerializeField] private float decelerationDuration = 0.6f;

    [Tooltip("Overshoot amount for bounce effect when stopping (pixels)")]
    [SerializeField] private float bounceOvershoot = 15f;

    [Tooltip("Duration of the bounce-back after overshoot")]
    [SerializeField] private float bounceDuration = 0.15f;

    // Reference to the symbol database for random selection
    private SymbolDatabase _symbolDatabase;

    // Current symbol data displayed on this reel
    private SymbolData _currentSymbol;

    // Track the strip's scroll offset for recycling
    private float _scrollOffset = 0f;

    // Spinning state flag
    private bool _isSpinning = false;

    /// <summary>
    /// The final symbol this reel landed on after spinning.
    /// </summary>
    public SymbolData CurrentSymbol => _currentSymbol;

    /// <summary>
    /// Whether this reel is currently in a spin animation.
    /// </summary>
    public bool IsSpinning => _isSpinning;

    /// <summary>
    /// Initialize the reel with a reference to the symbol database.
    /// Must be called before the first spin.
    /// </summary>
    public void Initialize(SymbolDatabase database)
    {
        _symbolDatabase = database;

        // Set initial random symbols on all 3 positions
        SetSymbolSprite(prevSymbolImage, _symbolDatabase.GetRandomSymbol());
        _currentSymbol = _symbolDatabase.GetRandomSymbol();
        SetSymbolSprite(currentSymbolImage, _currentSymbol);
        SetSymbolSprite(nextSymbolImage, _symbolDatabase.GetRandomSymbol());
    }

    /// <summary>
    /// Start spinning this reel. The reel will keep spinning until StopSpin is called.
    /// </summary>
    public void StartSpin()
    {
        if (_isSpinning) return;
        _isSpinning = true;
        _scrollOffset = 0f;
        stripTransform.anchoredPosition = Vector2.zero;
        StartCoroutine(SpinCoroutine());
    }

    /// <summary>
    /// Stop the reel and land on the specified target symbol.
    /// The reel will decelerate smoothly and snap to the target.
    /// </summary>
    /// <param name="targetSymbol">The symbol to land on</param>
    public void StopSpin(SymbolData targetSymbol)
    {
        if (!_isSpinning) return;
        StartCoroutine(StopCoroutine(targetSymbol));
    }

    /// <summary>
    /// Core spinning coroutine. Accelerates to full speed, then scrolls
    /// continuously, recycling symbols that exit the viewport.
    /// Runs until the stop coroutine takes over.
    /// </summary>
    private IEnumerator SpinCoroutine()
    {
        float speed = 0f;
        float elapsed = 0f;

        // Phase 1: Accelerate to full speed using ease-in curve
        while (elapsed < accelerationDuration && _isSpinning)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / accelerationDuration);
            // Quadratic ease-in for smooth acceleration
            speed = maxSpinSpeed * (t * t);
            ScrollStrip(speed);
            yield return null;
        }

        // Phase 2: Full speed — continue until StopSpin is called
        while (_isSpinning)
        {
            ScrollStrip(maxSpinSpeed);
            yield return null;
        }
    }

    /// <summary>
    /// Handles the deceleration and final snap when stopping.
    /// Sets the target symbol, decelerates smoothly, then applies
    /// a subtle bounce effect for a polished feel.
    /// </summary>
    private IEnumerator StopCoroutine(SymbolData targetSymbol)
    {
        // Wait for the current cycle to complete (next symbol swap)
        // so we can set the target as the next symbol to appear
        while (_scrollOffset < cellHeight * 0.5f)
        {
            yield return null;
        }

        // Set the next symbol to our target — this is what we'll land on
        SetSymbolSprite(nextSymbolImage, targetSymbol);

        // Calculate remaining distance to travel to center the target
        float remainingDistance = cellHeight - _scrollOffset;

        // Phase 3: Decelerate — ease-out from current speed to zero
        float elapsed = 0f;
        float startSpeed = maxSpinSpeed;
        float distanceTraveled = 0f;

        while (distanceTraveled < remainingDistance)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / decelerationDuration);
            // Quadratic ease-out for smooth deceleration
            float easedT = 1f - (1f - t) * (1f - t);
            float currentSpeed = Mathf.Lerp(startSpeed, 0f, easedT);

            float delta = currentSpeed * Time.deltaTime;
            distanceTraveled += delta;
            _scrollOffset += delta;

            // Clamp to not overshoot the target position
            if (_scrollOffset >= cellHeight)
            {
                _scrollOffset = cellHeight;
                break;
            }

            // Apply position
            stripTransform.anchoredPosition = new Vector2(0f, _scrollOffset);
            yield return null;
        }

        // Snap: Cycle symbols and reset position
        CycleSymbols();
        _currentSymbol = targetSymbol;

        // Bounce effect: overshoot past target then spring back
        if (bounceOvershoot > 0f)
        {
            yield return StartCoroutine(BounceEffect());
        }

        _isSpinning = false;
    }

    /// <summary>
    /// Scrolls the strip upward by the given speed, handling symbol
    /// recycling when a full cell height has been traversed.
    /// </summary>
    private void ScrollStrip(float speed)
    {
        _scrollOffset += speed * Time.deltaTime;

        // Check if we've scrolled past one full cell — time to recycle
        if (_scrollOffset >= cellHeight)
        {
            _scrollOffset -= cellHeight;
            CycleSymbols();

            // Assign a new random symbol to the incoming position
            SetSymbolSprite(nextSymbolImage, _symbolDatabase.GetRandomSymbol());
        }

        // Apply the scroll offset to the strip's position
        // Moving UP makes symbols appear to scroll DOWN through the viewport
        stripTransform.anchoredPosition = new Vector2(0f, _scrollOffset);
    }

    /// <summary>
    /// Cycles the three symbol images: next becomes current, current becomes prev,
    /// and prev gets recycled to the next position. This creates the illusion
    /// of continuous scrolling with only 3 Image components.
    /// </summary>
    private void CycleSymbols()
    {
        // Shift sprites up the chain
        prevSymbolImage.sprite = currentSymbolImage.sprite;
        currentSymbolImage.sprite = nextSymbolImage.sprite;

        // Reset strip position after cycling
        _scrollOffset = 0f;
        stripTransform.anchoredPosition = Vector2.zero;
    }

    /// <summary>
    /// Applies a subtle bounce (overshoot + spring back) effect
    /// for a polished reel stop animation.
    /// </summary>
    private IEnumerator BounceEffect()
    {
        float elapsed = 0f;
        float halfDuration = bounceDuration * 0.5f;

        // Overshoot upward
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / halfDuration);
            float offset = bounceOvershoot * Mathf.Sin(t * Mathf.PI * 0.5f);
            stripTransform.anchoredPosition = new Vector2(0f, offset);
            yield return null;
        }

        // Spring back to center
        elapsed = 0f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / halfDuration);
            float offset = bounceOvershoot * (1f - Mathf.Sin(t * Mathf.PI * 0.5f));
            stripTransform.anchoredPosition = new Vector2(0f, offset);
            yield return null;
        }

        // Ensure final position is exact
        stripTransform.anchoredPosition = Vector2.zero;
    }

    /// <summary>
    /// Helper to set a symbol sprite on an Image component.
    /// </summary>
    private void SetSymbolSprite(Image image, SymbolData symbol)
    {
        if (image != null && symbol != null)
        {
            image.sprite = symbol.symbolSprite;
        }
    }
}
