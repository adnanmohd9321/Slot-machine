using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Controls the slot machine lever interaction.
/// Swaps between up/down lever sprites on click and triggers a spin.
/// The lever serves as an alternative to the spin button.
/// </summary>
public class LeverController : MonoBehaviour, IPointerClickHandler
{
    [Header("Lever Sprites")]
    [Tooltip("Lever sprite in the UP (idle) position — slot-machine2.png")]
    [SerializeField] private Sprite leverUpSprite;

    [Tooltip("Lever sprite in the DOWN (pulled) position — slot-machine3.png")]
    [SerializeField] private Sprite leverDownSprite;

    [Header("References")]
    [Tooltip("The Image component displaying the lever")]
    [SerializeField] private Image leverImage;

    [Header("Animation")]
    [Tooltip("How long the lever stays in the down position (seconds)")]
    [SerializeField] private float leverDownDuration = 0.5f;

    // Prevents rapid clicking during animation
    private bool _isAnimating = false;

    /// <summary>
    /// Handles pointer click on the lever.
    /// Triggers the pull animation and starts a spin.
    /// </summary>
    public void OnPointerClick(PointerEventData eventData)
    {
        if (_isAnimating) return;
        if (GameManager.Instance.CurrentState != GameManager.GameState.Idle) return;

        StartCoroutine(PullLeverAnimation());
    }

    /// <summary>
    /// Animates the lever pull: swap to down sprite, wait, then return to up.
    /// Triggers the spin at the peak of the pull.
    /// </summary>
    private IEnumerator PullLeverAnimation()
    {
        _isAnimating = true;

        // Pull lever down
        if (leverImage != null && leverDownSprite != null)
            leverImage.sprite = leverDownSprite;

        // Trigger the spin at the moment of pull
        GameManager.Instance.OnSpinPressed();

        // Hold the lever down
        yield return new WaitForSeconds(leverDownDuration);

        // Release lever back up
        if (leverImage != null && leverUpSprite != null)
            leverImage.sprite = leverUpSprite;

        _isAnimating = false;
    }
}
