using Microsoft.Extensions.DependencyInjection;
using ONE_Classics_Nexus.WinForms.Forms.Appraisals;
using ONE_Classics_Nexus.WinForms.Forms.Appraisals.Services;
using ONE_Classics_Nexus.WinForms.Forms.Shell;
using ONE_Classics_Nexus.WinForms.Services;

namespace ONE_Classics_Nexus.WinForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        System.Windows.Forms.Application.EnableVisualStyles();
        System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

        var services = new ServiceCollection();

        services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri("https://localhost:5001/")
        });

        services.AddSingleton<IFormFactory, FormFactory>();
        services.AddSingleton<IAppraisalApiService, AppraisalApiService>();
        services.AddSingleton<IInspectionApiService, InspectionApiService>();
        services.AddSingleton<IVehicleApiService, VehicleApiService>();
        services.AddSingleton<IAppraisalWorkspaceService, AppraisalWorkspaceService>();
        services.AddTransient<AppraisalWorkspaceViewModel>();
        services.AddTransient<AppraisalWorkspaceForm>();
        services.AddTransient<MainShellForm>();

        using var serviceProvider = services.BuildServiceProvider();

        var mainShell = serviceProvider.GetRequiredService<MainShellForm>();
        System.Windows.Forms.Application.Run(mainShell);
    }
}
