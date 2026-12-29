using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace DesktopPanel
{
    public class SingleInstance : IDisposable
    {
        public event Action Signaled;
        public readonly bool IsFirst;

        readonly Mutex mutex;
        readonly EventWaitHandle signal;

        public SingleInstance()
        {
            mutex = new Mutex(true, "DesktopPanel.running", out IsFirst);
            signal = new EventWaitHandle(false, EventResetMode.AutoReset, "DesktopPanel.toggle");
            if (IsFirst) ThreadPool.RegisterWaitForSingleObject(signal, OnSignal, null, -1, false);
        }

        public void SignalFirst()
        {
            // else panel cant take focus
            AllowSetForegroundWindow(-1);
            signal.Set();
        }

        void OnSignal(object state, bool timedOut)
        {
            if (Signaled != null) Signaled();
        }

        public void Dispose()
        {
            signal.Dispose();
            mutex.Dispose();
        }

        [DllImport("user32.dll")]
        static extern bool AllowSetForegroundWindow(int processId);
    }
}
