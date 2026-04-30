using UnityEngine;

/// <summary>
/// Manages all game audio: spin, reel stop, win, and big win sounds.
/// Uses AudioSource components for playback with pitch variation
/// to prevent repetitive-sounding effects.
/// </summary>
public class AudioManager : MonoBehaviour
{
    [Header("Audio Clips")]
    [Tooltip("Sound played when reels start spinning")]
    [SerializeField] private AudioClip spinClip;

    [Tooltip("Sound played when each individual reel stops")]
    [SerializeField] private AudioClip reelStopClip;

    [Tooltip("Sound played on a regular win (2-match)")]
    [SerializeField] private AudioClip winClip;

    [Tooltip("Sound played on a jackpot (3-match)")]
    [SerializeField] private AudioClip bigWinClip;

    [Tooltip("Sound played on button clicks")]
    [SerializeField] private AudioClip buttonClickClip;

    [Header("Audio Sources")]
    [Tooltip("AudioSource for background/looping sounds (spin)")]
    [SerializeField] private AudioSource sfxSource;

    [Tooltip("Separate AudioSource for win fanfares")]
    [SerializeField] private AudioSource winSource;

    [Header("Settings")]
    [Tooltip("Random pitch variation range for variety (e.g., 0.05 = ±5%)")]
    [SerializeField] private float pitchVariation = 0.05f;

    /// <summary>
    /// Plays the spinning sound effect.
    /// </summary>
    public void PlaySpinSound()
    {
        PlayClip(sfxSource, spinClip);
    }

    /// <summary>
    /// Plays the reel stop "clunk" sound with slight pitch variation
    /// so consecutive stops don't sound identical.
    /// </summary>
    public void PlayReelStopSound()
    {
        PlayClipWithVariation(sfxSource, reelStopClip);
    }

    /// <summary>
    /// Plays the regular win celebration sound.
    /// </summary>
    public void PlayWinSound()
    {
        PlayClip(winSource, winClip);
    }

    /// <summary>
    /// Plays the jackpot/big win celebration sound.
    /// </summary>
    public void PlayBigWinSound()
    {
        PlayClip(winSource, bigWinClip);
    }

    /// <summary>
    /// Plays a button click sound for UI feedback.
    /// </summary>
    public void PlayButtonClick()
    {
        PlayClipWithVariation(sfxSource, buttonClickClip);
    }

    /// <summary>
    /// Plays an audio clip on the specified source.
    /// Uses PlayOneShot to allow overlapping sounds.
    /// </summary>
    private void PlayClip(AudioSource source, AudioClip clip)
    {
        if (source != null && clip != null)
        {
            source.pitch = 1f;
            source.PlayOneShot(clip);
        }
    }

    /// <summary>
    /// Plays a clip with slight random pitch variation for natural feel.
    /// </summary>
    private void PlayClipWithVariation(AudioSource source, AudioClip clip)
    {
        if (source != null && clip != null)
        {
            source.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            source.PlayOneShot(clip);
        }
    }
}
