namespace IconMaker;

internal static class StaWork
{
    public static Task Run(Action work) => Run(() =>
    {
        work();
        return 0;
    });

    public static Task<T> Run<T>(Func<T> work)
    {
        var source = new TaskCompletionSource<T>();
        var thread = new Thread(() =>
        {
            try
            {
                source.SetResult(work());
            }
            catch (Exception ex)
            {
                source.SetException(ex);
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;
        thread.Start();
        return source.Task;
    }
}
