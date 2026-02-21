using System;

namespace CustomSpawns.Utils
{
    public static class SafeCallWrapper
    {
        public static void SafeCall(Action action, string context, MessageBoxService? messageBoxService)
        {
            try
            {
                action();
            }
            catch (System.Exception e)
            {
                messageBoxService?.ShowCustomSpawnsErrorMessage(e, context);
            }
        }

        public static void SafeCall<T>(Action<T> action, T arg, string context, MessageBoxService? messageBoxService)
        {
            try
            {
                action(arg);
            }
            catch (System.Exception e)
            {
                messageBoxService?.ShowCustomSpawnsErrorMessage(e, context);
            }
        }

        public static void SafeCall<T1, T2>(Action<T1, T2> action, T1 arg1, T2 arg2, string context, MessageBoxService? messageBoxService)
        {
            try
            {
                action(arg1, arg2);
            }
            catch (System.Exception e)
            {
                messageBoxService?.ShowCustomSpawnsErrorMessage(e, context);
            }
        }
    }
}
