namespace DualSenseClient.Controllers.DualSense.Audio;

/// <summary>
/// Stand-in for the SoundFlow-backed USB render target in the net6.0 (Windows 7) build,
/// where SoundFlow is unavailable. It cannot be created, so
/// <see cref="DualSenseAudioForwarder"/> always runs without a USB transport there.
/// </summary>
public sealed class DualSenseUsbAudioTarget : IDisposable
{
    private DualSenseUsbAudioTarget()
    {
    }

    /// <summary>
    /// Always <c>false</c>: the render endpoint is never opened.
    /// </summary>
    public bool IsActive
    {
        get
        {
            return false;
        }
    }

    /// <summary>
    /// Never opens the render endpoint.
    /// </summary>
    /// <returns>Always <c>false</c>.</returns>
    public bool Start() => false;

    /// <summary>
    /// Discards the block.
    /// </summary>
    /// <param name="interleavedQuad">Interleaved four-channel PCM block.</param>
    public void Feed(ReadOnlySpan<short> interleavedQuad)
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
    public void Dispose()
    {
    }
}
