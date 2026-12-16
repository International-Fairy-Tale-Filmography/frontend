using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace FrontEnd.Web.Services;

public class EditorLinkService
{
    private const string StorageKey = "show_editor_links";

    private readonly IJSRuntime _js;
    private readonly NavigationManager _navigation;
    private bool _initialized;

    public EditorLinkService(IJSRuntime js, NavigationManager navigation)
    {
        _js = js;
        _navigation = navigation;
    }

    public bool Enabled { get; private set; }

    public event Action? Changed;

    public async Task InitializeAsync()
    {
        if (_initialized)
        {
            return;
        }

        _initialized = true;
        var stored = await _js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
        Enabled = string.Equals(stored, "true", StringComparison.OrdinalIgnoreCase);
        Changed?.Invoke();
    }

    public async Task SetEnabledAsync(bool enabled)
    {
        Enabled = enabled;
        await _js.InvokeVoidAsync("localStorage.setItem", StorageKey, enabled ? "true" : "false");
        Changed?.Invoke();
    }

    public string BuildEditUrl(string editorPage, Guid id)
    {
        return new Uri(new Uri(_navigation.BaseUri), $"dataeditor/{editorPage}?edit={id}").AbsoluteUri;
    }
}
