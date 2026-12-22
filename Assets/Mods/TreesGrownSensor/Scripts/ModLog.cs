using Timberborn.QuickNotificationSystem;

namespace Assets.Mods.TreesGrownSensor.Scripts
{
  // Shows debug messages in game with QuickNotificationService
  // and also writes them to Player.log.
  internal class ModLog {

    private const string Prefix = "[TreesGrownSensor] ";
    private readonly QuickNotificationService _quickNotificationService;

    public ModLog(QuickNotificationService quickNotificationService) {
      _quickNotificationService = quickNotificationService;
    }

    public void Info(string message) {
      UnityEngine.Debug.Log(Prefix + message);
      _quickNotificationService.SendNotification(Prefix + message);
    }

    public void Error(string message, System.Exception exception) {
      UnityEngine.Debug.LogError(Prefix + message);
      UnityEngine.Debug.LogException(exception);
      _quickNotificationService.SendNotification($"{Prefix}{message}: {exception.Message}");
    }

  }
}
