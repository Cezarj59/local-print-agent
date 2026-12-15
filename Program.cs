namespace PainelPizzaPrintAgent;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        using var mutex = new Mutex(initiallyOwned: true, "PainelPizzaPrintAgent.SingleInstance", out var createdNew);
        if (!createdNew) return;

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, args) => Log.Error("Erro não tratado na interface", args.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
            Log.Error("Erro não tratado no processo", args.ExceptionObject as Exception);

        ApplicationConfiguration.Initialize();
        Application.Run(new AgentApplicationContext());
    }
}
