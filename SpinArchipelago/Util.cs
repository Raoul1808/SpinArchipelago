using BepInEx;

namespace SpinArchipelago
{
    public static class Util
    {
        public static void Notify(string message, float timeAlive = 3f)
        {
            ThreadingHelper.Instance.StartSyncInvoke(() =>
            {
                NotificationSystemGUI.AddMessage(message, timeAlive);
            });
        }
    }
}
