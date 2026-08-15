using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace MouseRightClickGuard;

internal sealed class MouseGuard : IDisposable
{
    private const int WhMouseLl = 14;
    private const int WmLButtonDown = 0x0201;
    private const int WmLButtonUp = 0x0202;
    private const int WmRButtonDown = 0x0204;
    private const int WmRButtonUp = 0x0205;
    private const int VkLButton = 0x01;

    private readonly LowLevelMouseProc callback;
    private readonly IntPtr hookId;
    private long leftDownTick = -1;
    private long protectUntil = -1;
    private bool disposed;

    public const int DefaultProtectionMs = 300;

    public bool Enabled { get; set; }
    public int ProtectionMs { get; set; } = DefaultProtectionMs;

    public long LeftDownCount { get; private set; }
    public long LeftUpCount { get; private set; }
    public long RightDownCount { get; private set; }
    public long RightUpCount { get; private set; }
    public long BlockedRightDownCount { get; private set; }
    public long BlockedRightUpCount { get; private set; }

    public event Action<string>? EventReceived;

    public MouseGuard()
    {
        callback = HookCallback;

        using Process process = Process.GetCurrentProcess();
        using ProcessModule module = process.MainModule
            ?? throw new InvalidOperationException("The current process module is unavailable.");

        hookId = SetWindowsHookEx(
            WhMouseLl,
            callback,
            GetModuleHandle(module.ModuleName),
            0);

        if (hookId == IntPtr.Zero)
            throw new Win32Exception();
    }

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0 && !disposed)
        {
            long now = Environment.TickCount64;
            int message = wParam.ToInt32();

            if (message == WmLButtonDown)
            {
                LeftDownCount++;
                leftDownTick = now;
                protectUntil = Math.Max(protectUntil, now + ProtectionMs);
                RaiseEvent("LEFT DOWN");
            }
            else if (message == WmLButtonUp)
            {
                LeftUpCount++;
                protectUntil = Math.Max(protectUntil, now + ProtectionMs);
                RaiseEvent("LEFT UP");
            }
            else if (message == WmRButtonDown)
            {
                RightDownCount++;

                bool block = Enabled &&
                    leftDownTick >= 0 &&
                    now >= leftDownTick &&
                    now <= protectUntil;

                if (Enabled && (GetAsyncKeyState(VkLButton) & 0x8000) != 0)
                    block = true;

                if (block)
                {
                    BlockedRightDownCount++;
                    RaiseEvent("RIGHT DOWN -- BLOCKED");
                    return (IntPtr)1;
                }

                RaiseEvent("RIGHT DOWN -- ALLOWED");
            }
            else if (message == WmRButtonUp)
            {
                RightUpCount++;
                bool block = Enabled && leftDownTick >= 0 && now <= protectUntil;

                if (block)
                {
                    BlockedRightUpCount++;
                    RaiseEvent("RIGHT UP -- BLOCKED");
                    return (IntPtr)1;
                }

                RaiseEvent("RIGHT UP -- ALLOWED");
            }
        }

        return CallNextHookEx(hookId, nCode, wParam, lParam);
    }

    private void RaiseEvent(string message) => EventReceived?.Invoke(message);

    public void ResetDiagnostics()
    {
        LeftDownCount = 0;
        LeftUpCount = 0;
        RightDownCount = 0;
        RightUpCount = 0;
        BlockedRightDownCount = 0;
        BlockedRightUpCount = 0;
    }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        UnhookWindowsHookEx(hookId);
        GC.KeepAlive(callback);
    }

    private delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc callback, IntPtr module, uint threadId);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnhookWindowsHookEx(IntPtr hook);

    [DllImport("user32.dll")]
    private static extern IntPtr CallNextHookEx(IntPtr hook, int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int virtualKey);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr GetModuleHandle(string? moduleName);
}
