using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Media;
using System.Windows.Threading;

enum SoundEffect { click, roll, purr, fall, voice }

static class SoundEffects
{
    public static readonly SoundEffect[] All = (SoundEffect[])Enum.GetValues(typeof(SoundEffect));
    public static string Label(this SoundEffect kind) => Lang.L("sound." + kind);
    public static Act PreviewAct(this SoundEffect kind)
    {
        switch (kind)
        {
            case SoundEffect.click: return Act.leftPaw;
            case SoundEffect.roll: return Act.roll;
            case SoundEffect.purr: return Act.purr;
            case SoundEffect.fall: return Act.fall;
            default: return Act.meow;
        }
    }
    public static SoundEffect? Of(Act a)
    {
        switch (a)
        {
            case Act.leftPaw: case Act.rightPaw: case Act.bothPaws: return SoundEffect.click;
            case Act.roll: return SoundEffect.roll;
            case Act.purr: return SoundEffect.purr;
            case Act.fall: return SoundEffect.fall;
            case Act.meow: return SoundEffect.voice;
            default: return null;
        }
    }
}

/// Short sounds for what the cat does. The files are made by promo/sound.py and live inside the .exe.
static class Sounds
{
    public static readonly string[] Names = new[] { "tap", "tap2", "roll", "purr", "purr-hamster", "fall" }.Concat(Enum.GetNames(typeof(Animal)).Where(a => a != nameof(Animal.corgi)).Select(a => "voice-" + a)).ToArray();
    public static string Name(Act a, Animal n)
    {
        var kind = SoundEffects.Of(a);
        if (kind == null) return null;
        switch (kind.Value)
        {
            case SoundEffect.click: return a == Act.rightPaw ? "tap2" : "tap";
            case SoundEffect.purr when n == Animal.hamster: return "purr-hamster";
            case SoundEffect.roll: case SoundEffect.purr: case SoundEffect.fall: return a.ToString();
            case SoundEffect.voice: return "voice-" + (n == Animal.corgi ? Animal.dog : n);
            default: return null;
        }
    }
    [StructLayout(LayoutKind.Sequential, Pack = 2)] struct Format { public ushort tag, channels; public uint rate, bytes; public ushort align, bits, extra; }
    [StructLayout(LayoutKind.Sequential)] struct Header { public IntPtr data; public uint length, recorded; public IntPtr user; public uint flags, loops; public IntPtr next, reserved; }
    [DllImport("winmm.dll")] static extern int waveOutOpen(out IntPtr h, int device, ref Format f, IntPtr cb, IntPtr inst, int flags);
    [DllImport("winmm.dll")] static extern int waveOutPrepareHeader(IntPtr h, IntPtr hdr, int size);
    [DllImport("winmm.dll")] static extern int waveOutUnprepareHeader(IntPtr h, IntPtr hdr, int size);
    [DllImport("winmm.dll")] static extern int waveOutWrite(IntPtr h, IntPtr hdr, int size);
    [DllImport("winmm.dll")] static extern int waveOutReset(IntPtr h);
    [DllImport("winmm.dll")] static extern int waveOutClose(IntPtr h);

    sealed class Wave { public Format f; public short[] samples; }
    static readonly Dictionary<string, Wave> cache = new Dictionary<string, Wave>();
    static readonly Dictionary<string, DateTime> began = new Dictionary<string, DateTime>();
    static int playing, ownPcmPlaying;

    static Wave Load(string n)
    {
        lock (cache)
        {
            if (cache.TryGetValue(n, out var hit)) return hit;
            using (var r = new BinaryReader(Assembly.GetExecutingAssembly().GetManifestResourceStream(n + ".wav") ?? throw new FileNotFoundException(n)))
            {
                var w = new Wave(); r.ReadBytes(12);
                while (w.samples == null)
                {
                    string id = new string(r.ReadChars(4)); int size = r.ReadInt32();
                    if (id == "fmt ") { w.f = new Format { tag = r.ReadUInt16(), channels = r.ReadUInt16(), rate = r.ReadUInt32(), bytes = r.ReadUInt32(), align = r.ReadUInt16(), bits = r.ReadUInt16() }; r.ReadBytes(size - 16); }
                    else if (id == "data") { var b = r.ReadBytes(size); w.samples = new short[b.Length / 2]; Buffer.BlockCopy(b, 0, w.samples, 0, w.samples.Length * 2); }
                    else r.ReadBytes(size);
                }
                return cache[n] = w;
            }
        }
    }
    public static void Play(Act a, Animal animal, double volume)
    {
        var n = Name(a, animal); if (n == null) return;
        lock (began)    // holding a volume key must not stutter
        {
            if (!n.StartsWith("tap") && began.TryGetValue(n, out var t) && (DateTime.UtcNow - t).TotalSeconds < 0.45) return;
            if (playing >= 6) return;
            began[n] = DateTime.UtcNow; playing++;
        }
        ThreadPool.QueueUserWorkItem(_ => { try { Out(n, volume); } finally { lock (began) playing--; } });      // waking the speakers must never stall the cat
    }
    static bool Out(string n, double volume)
    {
        return Out(Load(n), volume);
    }
    static bool Out(Wave w, double volume)
    {
        var f = w.f; var s = Array.ConvertAll(w.samples, x => (short)(x * volume));
        if (waveOutOpen(out var h, -1, ref f, IntPtr.Zero, IntPtr.Zero, 0) != 0) return false;      // no speakers
        var pin = GCHandle.Alloc(s, GCHandleType.Pinned); int size = Marshal.SizeOf(typeof(Header)); var hdr = Marshal.AllocHGlobal(size);
        try
        {
            Marshal.StructureToPtr(new Header { data = pin.AddrOfPinnedObject(), length = (uint)s.Length * 2 }, hdr, false);
            if (waveOutPrepareHeader(h, hdr, size) != 0 || waveOutWrite(h, hdr, size) != 0) return false;
            var end = DateTime.UtcNow.AddSeconds((double)s.Length / f.channels / f.rate + 2);
            while ((((Header)Marshal.PtrToStructure(hdr, typeof(Header))).flags & 1) == 0 && DateTime.UtcNow < end) Thread.Sleep(15);
            return true;
        }
        finally { waveOutReset(h); waveOutUnprepareHeader(h, hdr, size); waveOutClose(h); pin.Free(); Marshal.FreeHGlobal(hdr); }
    }
    // PCM WAV can be decoded without WPF media services (which may be absent on Windows Server).
    // Only accept complete, aligned, 16-bit mono/stereo PCM; other formats use Windows' media player.
    static Wave ReadPcm(string file)
    {
        if (!string.Equals(Path.GetExtension(file), ".wav", StringComparison.OrdinalIgnoreCase)) return null;
        try
        {
            using (var r = new BinaryReader(File.OpenRead(file)))
            {
                var stream = r.BaseStream;
                if (stream.Length < 44 || stream.Length > 32 * 1024 * 1024 || r.ReadUInt32() != 0x46464952) return null;
                long end = 8L + r.ReadUInt32();
                if (end > stream.Length || end < 44 || r.ReadUInt32() != 0x45564157) return null;
                Format f = default; bool format = false; long data = -1; uint size = 0;
                while (stream.Position + 8 <= end)
                {
                    uint id = r.ReadUInt32(), len = r.ReadUInt32(); long next = stream.Position + len + (len & 1);
                    if (next > end) return null;
                    if (id == 0x20746d66 && len >= 16)
                    {
                        f = new Format { tag = r.ReadUInt16(), channels = r.ReadUInt16(), rate = r.ReadUInt32(), bytes = r.ReadUInt32(), align = r.ReadUInt16(), bits = r.ReadUInt16() };
                        format = true;
                    }
                    else if (id == 0x61746164 && data < 0) { data = stream.Position; size = len; }
                    stream.Position = next;
                }
                if (!format || f.tag != 1 || f.channels < 1 || f.channels > 2 || f.bits != 16 || f.rate < 8000 || f.rate > 192000 ||
                    f.align != f.channels * 2 || f.bytes != f.rate * f.align || data < 0 || size == 0 || size % f.align != 0) return null;
                stream.Position = data; var bytes = r.ReadBytes((int)size); if (bytes.Length != size) return null;
                var samples = new short[bytes.Length / 2]; Buffer.BlockCopy(bytes, 0, samples, 0, bytes.Length);
                return new Wave { f = f, samples = samples };
            }
        }
        catch (IOException) { return null; }
        catch (UnauthorizedAccessException) { return null; }
    }

    // ---- own recordings: anything Windows can play, on a thread of its own because the player needs one with messages.
    static Dispatcher stage; static MediaPlayer player; static readonly object door = new object();
    static Dispatcher Stage()
    {
        lock (door)
        {
            if (stage != null) return stage; var ready = new ManualResetEvent(false);
            var t = new Thread(() => { stage = Dispatcher.CurrentDispatcher; ready.Set(); Dispatcher.Run(); }) { IsBackground = true, Name = "recordings" }; t.SetApartmentState(ApartmentState.STA); t.Start(); ready.WaitOne(); return stage;
        }
    }
    public static void PlayFile(string file, double volume)
    {
        lock (began) { if (began.TryGetValue("own", out var t) && (DateTime.UtcNow - t).TotalSeconds < 0.45) return; began["own"] = DateTime.UtcNow; }
        ThreadPool.QueueUserWorkItem(_ =>
        {
            try
            {
                var pcm = ReadPcm(file);
                if (pcm != null)
                {
                    if (Interlocked.CompareExchange(ref ownPcmPlaying, 1, 0) != 0) return;
                    try { Out(pcm, volume); } finally { Volatile.Write(ref ownPcmPlaying, 0); }
                    return;
                }
                Stage().BeginInvoke(new Action(() => { player?.Close(); var p = player = new MediaPlayer { Volume = volume }; p.MediaEnded += (o, e) => p.Close(); p.MediaFailed += (o, e) => p.Close(); p.Open(new Uri(file)); p.Play(); }));
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        });       // closed at the end, so the file isn't held
    }
    internal static bool IsPcm(string file) => ReadPcm(file) != null;
    /// Whether Windows can play it, and it has sound.
    public static bool Playable(string file)
    {
        if (ReadPcm(file) != null) return true;
        var done = new ManualResetEvent(false); bool good = false; MediaPlayer p = null; var s = Stage();
        s.BeginInvoke(new Action(() => { p = new MediaPlayer { IsMuted = true }; p.MediaOpened += (o, e) => { good = p.HasAudio; done.Set(); }; p.MediaFailed += (o, e) => done.Set(); p.Open(new Uri(file)); }));
        done.WaitOne(8000); s.Invoke(new Action(() => p.Close())); return good;
    }

    /// For the tests: the sounds that are missing or empty.
    public static string[] Broken() => Names.Where(n => { try { var w = Load(n); return w.samples.Length < 1000 || w.f.bits != 16; } catch (IOException) { return true; } }).ToArray();
}
