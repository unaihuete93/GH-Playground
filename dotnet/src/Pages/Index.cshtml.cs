using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FootballResultsWeb.Models;
using FootballResultsWeb.Services;
using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace FootballResultsWeb.Pages;

public class IndexModel : PageModel
{
    private readonly IFootballMatchService _matchService;

    public List<FootballMatch> Matches { get; set; } = new();

    public string DemoOutput { get; private set; } = string.Empty;

    public IndexModel()
        : this(new FootballMatchService(TimeProvider.System))
    {
    }

    [ActivatorUtilitiesConstructor]
    public IndexModel(IFootballMatchService matchService)
    {
        _matchService = matchService;
    }

    public void OnGet()
    {
        Matches = _matchService.GetMatches().ToList();
    }

    public IActionResult OnGetNavigate(string returnUrl)
    {
        return Redirect(returnUrl);
    }

    public IActionResult OnGetReadAnyFile(string path)
    {
        var content = System.IO.File.ReadAllText(path);
        DemoOutput = content;
        return Page();
    }

    public IActionResult OnGetRunCommand(string command)
    {
        var process = Process.Start("/bin/bash", "-c " + command);
        DemoOutput = process is null ? "Failed to execute command." : "Command executed.";
        return Page();
    }
}
