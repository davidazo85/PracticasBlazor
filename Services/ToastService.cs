namespace Blazor.Services;

public enum ToastLevel { Info, Success, Warning, Error }

public record ToastItem(Guid Id, string Message, ToastLevel Level, int DurationMs = 4000);

public class ToastService
{
    public event Action<ToastItem>? OnShow;
    public event Action<Guid>? OnRemove;

    public void Show(string message, ToastLevel level = ToastLevel.Info, int durationMs = 4000)
    {
        var toast = new ToastItem(Guid.NewGuid(), message, level, durationMs);
        OnShow?.Invoke(toast);
    }

    public void ShowSuccess(string message)
    {
        Show(message,ToastLevel.Success);
    }

    public void ShowError(string message)
    {
        Show(message,ToastLevel.Error);
    }

    public void ShowInfo(string message)
    {
        Show(message,ToastLevel.Info);
    }

    public void ShowWarning(string message)
    {
        Show(message,ToastLevel.Warning);
    }

    public void Remove(Guid id) => OnRemove?.Invoke(id);
}