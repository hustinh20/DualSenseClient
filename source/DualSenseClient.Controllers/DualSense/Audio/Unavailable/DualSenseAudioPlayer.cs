namespace DualSenseClient.Controllers.DualSense.Audio;

/// <summary>
/// Stand-in for the SoundFlow-backed file player in the net6.0 (Windows 7) build, where
/// SoundFlow is unavailable. It cannot be created; it only keeps the members that the GUI
/// binds to, so audio playback is simply absent from that build.
/// </summary>
public sealed class DualSenseAudioPlayer : IDisposable
{
    private DualSenseAudioPlayer()
    {
    }

    /// <summary>
    /// Always <c>false</c>.
    /// </summary>
    public bool IsPlaying
    {
        get
        {
            return false;
        }
    }

    /// <summary>
    /// Always <see cref="TimeSpan.Zero"/>.
    /// </summary>
    public TimeSpan Position
    {
        get
        {
            return TimeSpan.Zero;
        }
    }

    /// <summary>
    /// Always <see cref="TimeSpan.Zero"/>.
    /// </summary>
    public TimeSpan Duration
    {
        get
        {
            return TimeSpan.Zero;
        }
    }

    /// <summary>
    /// Never raised.
    /// </summary>
    public event EventHandler? PositionChanged
    {
        add
        {
        }
        remove
        {
        }
    }

    /// <summary>
    /// Never raised.
    /// </summary>
    public event EventHandler? StateChanged
    {
        add
        {
        }
        remove
        {
        }
    }

    /// <summary>
    /// Never raised.
    /// </summary>
    public event EventHandler? PlaybackEnded
    {
        add
        {
        }
        remove
        {
        }
    }

    /// <summary>
    /// Not supported in this build.
    /// </summary>
    /// <param name="path">Path of the audio file to load.</param>
    /// <exception cref="PlatformNotSupportedException">Always.</exception>
    public void OpenFile(string path) => throw new PlatformNotSupportedException("Audio playback needs .NET 8 or later.");

    /// <summary>
    /// Does nothing.
    /// </summary>
    public void ApplyOptions(bool desktop, bool speaker, bool headset, bool haptics, byte speakerVolume, float hapticStrength)
    {
    }

    /// <summary>
    /// Does nothing.
    /// </summary>
    public void Play()
    {
    }

    /// <summary>
    /// Does nothing.
    /// </summary>
    public void Pause()
    {
    }

    /// <summary>
    /// Does nothing.
    /// </summary>
    public void Stop()
    {
    }

    /// <summary>
    /// Does nothing.
    /// </summary>
    /// <param name="position">Requested position.</param>
    public void Seek(TimeSpan position)
    {
    }

    /// <summary>
    /// Does nothing.
    /// </summary>
    public void Dispose()
    {
    }
}
