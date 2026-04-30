using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles win celebration animations on the reel symbols.
/// When a win occurs, the matching symbols pulse/glow to highlight the win.
/// </summary>
public class WinAnimator : MonoBehaviour
{
    [Header("Animation Settings")]
    [Tooltip("Number of times the symbols pulse during win animation")]
    [SerializeField] private int pulseCount = 3;

    [Tooltip("Duration of each pulse cycle (seconds)")]
    [SerializeField] private float pulseDuration = 0.4f;

    [Tooltip("Maximum scale during pulse")]
    [SerializeField] private float pulseScale = 1.2f;

    [Tooltip("Color tint applied during pulse highlight")]
    [SerializeField] private Color highlightColor = new Color(1f, 1f, 0.5f, 1f);

    /// <summary>
    /// Plays a pulse animation on the given symbol images.
    /// The symbols scale up/down and flash a highlight color.
    /// </summary>
    /// <param name="symbolImages">The Image components to animate</param>
    public void PlayWinAnimation(Image[] symbolImages)
    {
        StartCoroutine(PulseAnimation(symbolImages));
    }

    /// <summary>
    /// Stops any running win animation and resets symbols to normal.
    /// </summary>
    public void StopWinAnimation()
    {
        StopAllCoroutines();
    }

    /// <summary>
    /// Coroutine that pulses the given images multiple times.
    /// Each pulse: scale up + tint → scale down + normal color.
    /// </summary>
    private IEnumerator PulseAnimation(Image[] images)
    {
        for (int i = 0; i < pulseCount; i++)
        {
            float elapsed = 0f;
            float halfDuration = pulseDuration * 0.5f;

            // Scale up + apply highlight
            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / halfDuration);
                float scale = Mathf.Lerp(1f, pulseScale, t);
                Color color = Color.Lerp(Color.white, highlightColor, t);

                foreach (var img in images)
                {
                    if (img != null)
                    {
                        img.transform.localScale = Vector3.one * scale;
                        img.color = color;
                    }
                }
                yield return null;
            }

            // Scale back down + remove highlight
            elapsed = 0f;
            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / halfDuration);
                float scale = Mathf.Lerp(pulseScale, 1f, t);
                Color color = Color.Lerp(highlightColor, Color.white, t);

                foreach (var img in images)
                {
                    if (img != null)
                    {
                        img.transform.localScale = Vector3.one * scale;
                        img.color = color;
                    }
                }
                yield return null;
            }
        }

        // Ensure final state is clean
        foreach (var img in images)
        {
            if (img != null)
            {
                img.transform.localScale = Vector3.one;
                img.color = Color.white;
            }
        }
    }
}
