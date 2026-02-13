using Microsoft.AspNetCore.Components;

namespace JournalWeb.Components.Services;

public class MyDialogService
{
    // Событие, на которое подпишется MainLayout
    public event Action<string, RenderFragment> OnShow; 

    private TaskCompletionSource<bool> _completionSource;
    
    public Task<bool> ShowAsync(string title, RenderFragment body)
    {
        _completionSource = new TaskCompletionSource<bool>();
        OnShow?.Invoke(title, body);
        return _completionSource.Task; // Возвращаем задачу, которая будет ждать
    }

    public void Close(bool result) {
        _completionSource?.TrySetResult(result); // Завершаем задачу с результатом
    }
}