using AvianDataHub;

using var cancellation = new CancellationTokenSource();

ConsoleCancelEventHandler handler = (_, args) =>
{
    args.Cancel = true;
    cancellation.Cancel();
};

Console.CancelKeyPress += handler;

try
{
    return await CommandLine.RunAsync(
        args,
        Console.Out,
        Console.Error,
        cancellation.Token);
}
finally
{
    Console.CancelKeyPress -= handler;
}
