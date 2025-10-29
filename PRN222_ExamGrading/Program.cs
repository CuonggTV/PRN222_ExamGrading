using System.Diagnostics;
using PRN222_ExamGrading.Services;

var razorChecker = new RazorChecker();
var apiChecker = new ApiChecker();

// Path to your attached project’s Razor files
string razorRoot = @"D:\Workplace\FPT Education\25_FALL\PRN232\Labs\PRN222_ExamGrading\Source_Code\TrialTest\LionPetManagement_CuongTV";
string[] razorFiles = Directory.GetFiles(razorRoot, "*.cshtml", SearchOption.AllDirectories);

Console.WriteLine("🔍 Checking Razor files...\n");

foreach (var file in razorFiles)
{
    await razorChecker.CheckRazorStructureAsync(file);
}

Console.WriteLine("\n🌐 Checking API endpoints...\n");

// Launch the student project

string projectRoot = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, @"..\..\..\..")
);
string apiBaseUrl = LaunchSettingsHelper.GetApplicationUrl(projectRoot + @"\Source_Code\TrialTest\LionPetManagement_CuongTV") ;

var psi = new ProcessStartInfo()
{
    FileName = "dotnet",
    Arguments = "run --project \"" +
                Path.Combine(projectRoot, @"Source_Code\TrialTest\LionPetManagement_CuongTV\LionPetManagement_CuongTV.csproj") + "\"",
    WorkingDirectory = projectRoot,
    UseShellExecute = false
};

var process = Process.Start(psi);

// Wait a few seconds for it to start
await Task.Delay(15000);

Console.WriteLine($"Using API URL: {apiBaseUrl}");
await apiChecker.CheckApiResponseAsync($"{apiBaseUrl}/api/values");

// Optionally stop it afterwards
process.Kill();

Console.WriteLine("\n✅ All checks complete!");