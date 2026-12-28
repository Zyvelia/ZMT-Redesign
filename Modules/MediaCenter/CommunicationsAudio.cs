using System.Diagnostics;
using System.Runtime.InteropServices;
using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;

namespace ZMediaCenter;

// Opt out of Windows communications ducking for this process only.
// Do not change the endpoint volume, other applications' mixer levels, or global settings.
internal static class CommunicationsAudio
{
    private static readonly Guid DeviceEnumeratorClass = new("BCDE0395-E52F-467C-8E3D-C4579291692E");
    private static readonly Guid SessionManagerId = new("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F");

    // Called before starting an audio stream, including after WASAPI rebuilds its output.
    internal static void Prepare(string? endpointId = null, bool includeDefaultEndpoints = true)
    {
        BestEffort(() =>
        {
            using var devices = new MMDeviceEnumerator();
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(endpointId)) ids.Add(endpointId);
            if (includeDefaultEndpoints)
            foreach (var role in new[] { Role.Console, Role.Multimedia })
                BestEffort(() =>
                {
                    using var device = devices.GetDefaultAudioEndpoint(DataFlow.Render, role);
                    ids.Add(device.ID);
                });
            foreach (var id in ids) BestEffort(() => ProtectEndpoint(id, true));
        });
    }

    // Some media engines create their own session GUID or switch endpoints.
    // Discover only sessions belonging to this process on a background thread.
    internal static void ProtectExistingSessions()
    {
        BestEffort(() =>
        {
            using var devices = new MMDeviceEnumerator();
            foreach (var endpoint in devices.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active))
                BestEffort(() =>
                {
                    using (endpoint) ProtectEndpoint(endpoint.ID, false);
                });
        });
    }

    private static void ProtectEndpoint(string endpointId, bool prepareDefaultSession)
    {
        object? enumerator = null, endpoint = null, manager = null, sessions = null;
        try
        {
            enumerator = Activator.CreateInstance(Type.GetTypeFromCLSID(DeviceEnumeratorClass, true)!);
            var deviceEnumerator = (IDeviceEnumerator)enumerator!;
            Marshal.ThrowExceptionForHR(deviceEnumerator.GetDevice(endpointId, out var device));
            endpoint = device;
            var managerId = SessionManagerId;
            Marshal.ThrowExceptionForHR(device.Activate(ref managerId, 1, IntPtr.Zero, out var service));
            manager = service;
            var audioManager = (ISessionManager)service;

            // NULL session GUID identifies the calling process's default non-cross-process
            // session (the one NAudio WasapiOut initializes with Guid.Empty).
            if (prepareDefaultSession) BestEffort(() =>
            {
                IAudioSessionControl? control = null;
                try
                {
                    Marshal.ThrowExceptionForHR(audioManager.GetAudioSessionControl(IntPtr.Zero, 0, out control));
                    Protect(control);
                }
                finally { Release(control); }
            });

            Marshal.ThrowExceptionForHR(audioManager.GetSessionEnumerator(out var list));
            sessions = list;
            Marshal.ThrowExceptionForHR(list.GetCount(out var count));
            for (int i = 0; i < count; i++)
            {
                IAudioSessionControl? control = null;
                try
                {
                    Marshal.ThrowExceptionForHR(list.GetSession(i, out control));
                    Protect(control);
                }
                catch (Exception ex) { Debug.WriteLine("Media Center audio session unavailable: " + ex.Message); }
                finally { Release(control); }
            }
        }
        finally
        {
            Release(sessions);
            Release(manager);
            Release(endpoint);
            Release(enumerator);
        }
    }

    private static void Protect(IAudioSessionControl? control)
    {
        if (control is not IAudioSessionControl2 session) return;
        // S_OK identifies a single-process session; reject cross-process sessions.
        if (session.GetProcessId(out var pid) != 0 || pid != (uint)Environment.ProcessId) return;
        if (session.IsSystemSoundsSession() != 1) return; // S_FALSE = not system sounds
        Marshal.ThrowExceptionForHR(session.SetDuckingPreference(true));
    }

    private static void BestEffort(Action action)
    {
        try { action(); }
        catch (Exception ex) { Debug.WriteLine("Media Center communications audio unavailable: " + ex.Message); }
    }

    private static void Release(object? value)
    {
        if (value != null && Marshal.IsComObject(value)) Marshal.ReleaseComObject(value);
    }

    // NAudio 2.2.1 exposes IAudioSessionControl2 but not the underlying device/session
    // manager interfaces. Define the required COM ABI slots in their SDK order.
    [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IDeviceEnumerator
    {
        [PreserveSig] int EnumAudioEndpoints(int flow, uint stateMask, out IntPtr unused);
        [PreserveSig] int GetDefaultAudioEndpoint(int flow, int role, out IDevice device);
        [PreserveSig] int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id, out IDevice device);
    }

    [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IDevice
    {
        [PreserveSig] int Activate(ref Guid iid, uint clsctx, IntPtr activationParams,
            [MarshalAs(UnmanagedType.IUnknown)] out object service);
    }

    [ComImport, Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface ISessionManager
    {
        [PreserveSig] int GetAudioSessionControl(IntPtr sessionId, uint streamFlags, out IAudioSessionControl control);
        [PreserveSig] int GetSimpleAudioVolume(IntPtr sessionId, uint streamFlags, out IntPtr unused);
        [PreserveSig] int GetSessionEnumerator(out ISessionEnumerator enumerator);
    }

    [ComImport, Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface ISessionEnumerator
    {
        [PreserveSig] int GetCount(out int count);
        [PreserveSig] int GetSession(int index, out IAudioSessionControl control);
    }
}

public partial class PlayerWindow
{
    private Task? communicationsAudioScan;
    private long nextCommunicationsAudioScan;

    private void TickCommunicationsAudio()
    {
        if (!playing || communicationsAudioScan is { IsCompleted: false }) return;
        var now = Environment.TickCount64;
        if (now < nextCommunicationsAudioScan) return;
        nextCommunicationsAudioScan = now + 5000;
        communicationsAudioScan = Task.Run(CommunicationsAudio.ProtectExistingSessions);
    }
}
