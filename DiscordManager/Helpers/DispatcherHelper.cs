using Microsoft.UI.Dispatching;

namespace DiscordManager.Helpers;

public static class DispatcherHelper
{
    public static DispatcherQueue? MainDispatcher { get; set; }

    public static void RunOnUI(Action action)
    {
        var dispatcher = MainDispatcher;
        if (dispatcher is null || dispatcher.HasThreadAccess)
        {
            action();
            return;
        }

        dispatcher.TryEnqueue(() => action());
    }

    public static Task RunOnUIAsync(Action action)
    {
        var dispatcher = MainDispatcher;
        if (dispatcher is null || dispatcher.HasThreadAccess)
        {
            action();
            return Task.CompletedTask;
        }

        var tcs = new TaskCompletionSource<bool>();
        if (!dispatcher.TryEnqueue(() =>
        {
            try
            {
                action();
                tcs.SetResult(true);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        }))
        {
            tcs.TrySetResult(false);
        }

        return tcs.Task;
    }
}
