using System;

namespace CustomSpawns.Utils
{
    /**
     * Stops an exception thrown by a campaign event listener from reaching the game, where it would crash the
     * campaign. The exception is reported through the shared message box service instead.
     *
     * The service is held statically so that listeners can be wrapped without threading it through every
     * behaviour's constructor. It is set again on each campaign start by Main.
     */
    public static class SafeCallWrapper
    {
        private static MessageBoxService? _messageBoxService;

        public static void Initialise(MessageBoxService messageBoxService)
        {
            _messageBoxService = messageBoxService;
        }

        public static void SafeCall(Action action, string context)
        {
            try { action(); }
            catch (System.Exception e) { Report(e, context); }
        }

        public static void SafeCall<T1>(Action<T1> action, T1 a1, string context)
        {
            try { action(a1); }
            catch (System.Exception e) { Report(e, context); }
        }

        public static void SafeCall<T1, T2>(Action<T1, T2> action, T1 a1, T2 a2, string context)
        {
            try { action(a1, a2); }
            catch (System.Exception e) { Report(e, context); }
        }

        public static void SafeCall<T1, T2, T3>(Action<T1, T2, T3> action, T1 a1, T2 a2, T3 a3, string context)
        {
            try { action(a1, a2, a3); }
            catch (System.Exception e) { Report(e, context); }
        }

        public static void SafeCall<T1, T2, T3, T4>(Action<T1, T2, T3, T4> action, T1 a1, T2 a2, T3 a3, T4 a4,
            string context)
        {
            try { action(a1, a2, a3, a4); }
            catch (System.Exception e) { Report(e, context); }
        }

        public static void SafeCall<T1, T2, T3, T4, T5>(Action<T1, T2, T3, T4, T5> action, T1 a1, T2 a2, T3 a3,
            T4 a4, T5 a5, string context)
        {
            try { action(a1, a2, a3, a4, a5); }
            catch (System.Exception e) { Report(e, context); }
        }

        public static void SafeCall<T1, T2, T3, T4, T5, T6>(Action<T1, T2, T3, T4, T5, T6> action, T1 a1, T2 a2,
            T3 a3, T4 a4, T5 a5, T6 a6, string context)
        {
            try { action(a1, a2, a3, a4, a5, a6); }
            catch (System.Exception e) { Report(e, context); }
        }

        public static void Report(System.Exception e, string context)
        {
            try
            {
                _messageBoxService?.ShowCustomSpawnsErrorMessage(e, context);
            }
            catch
            {
                // Reporting must never be the thing that crashes the campaign.
            }
        }
    }
}
