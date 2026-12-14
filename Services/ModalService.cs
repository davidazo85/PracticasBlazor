using Microsoft.AspNetCore.Components;

public class ModalService
{
    public bool IsVisible { get; private set; }
    public bool IsShown { get; private set; } // Controla la clase CSS 'show'
    public string Title { get; private set; } = string.Empty;
    public Type? ComponentType { get; private set; }
    public Dictionary<string, object>? Parameters { get; private set; }

    private TaskCompletionSource<object?>? _tcs;

    public event Action? OnChange;

    public async Task<object?> ShowAsync<TComponent>(
        string title,
        Dictionary<string, object>? parameters = null) where TComponent : IComponent
    {
        Title = title;
        ComponentType = typeof(TComponent);
        Parameters = parameters;
        
        // 1. Renderiza el modal en el DOM (invisible aún)
        IsVisible = true;
        IsShown = false;
        _tcs = new TaskCompletionSource<object?>();
        NotifyStateChanged();

        // 2. Pequeña pausa para que el navegador registre el estado inicial y dispare la transición CSS
        await Task.Delay(20);
        IsShown = true;
        NotifyStateChanged();

        return await _tcs.Task;
    }

    public async Task CloseAsync(object? result = null)
    {
        if (!IsVisible) return;

        // 1. Quita la clase 'show' para iniciar el fade out
        IsShown = false;
        NotifyStateChanged();

        // 2. Espera la duración de la transición de Bootstrap (150ms por defecto)
        await Task.Delay(150);

        // 3. Oculta y limpia el DOM
        IsVisible = false;
        NotifyStateChanged();

        _tcs?.TrySetResult(result);
        _tcs = null;
        ComponentType = null;
        Parameters = null;
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}