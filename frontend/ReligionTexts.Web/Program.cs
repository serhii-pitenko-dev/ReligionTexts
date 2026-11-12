using System.Globalization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor;
using MudBlazor.Services;
using ReligionTexts.Web;
using ReligionTexts.Web.Demonstration;
using ReligionTexts.Web.Localization;
using ReligionTexts.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<ReaderApi>();
// The catalogue's tradition list, shared by the navigation and the home page (one request per app load).
builder.Services.AddScoped<TraditionDirectory>();
// The isolated sample provider of the fragmentary-transcription demonstration (INT-03): a static file, never the API.
builder.Services.AddScoped<FragmentaryDemoSampleProvider>();
builder.Services.AddScoped<CopticDemoSampleProvider>();
builder.Services.AddScoped<ClassicalChineseDemoSampleProvider>();
builder.Services.AddScoped<HebrewDemoSampleProvider>();
// The Parallels demonstration's static record (INT-03): no file and no API, so one instance serves the whole app.
builder.Services.AddSingleton<GospelParallelDemoProvider>();
// The timeline demonstration's static record (INT-03): HGV's dating of one papyrus, likewise with no file and no API.
builder.Services.AddSingleton<TimelineDemoProvider>();
// One instance for the whole app: it holds the theme state that the app bar and the settings page share.
builder.Services.AddSingleton<Preferences>();
builder.Services.AddLocalization();
// Menus and select lists fade in within 150 ms (UI_UX_GUIDELINES §5); with reduced motion they do not fade (app.css).
builder.Services.AddMudServices(config => config.PopoverOptions.Duration = TimeSpan.FromMilliseconds(150));
builder.Services.AddTransient<MudLocalizer, MudBlazorLocalizer>();

var host = builder.Build();

// The UI culture is applied before the app starts, so every string and number uses it from the first render
// (D-041, D-042). Changing it reloads the page on the same URL (UI_UX_GUIDELINES §18).
// The theme state is read here too, so the first render already has it.
var preferences = host.Services.GetRequiredService<Preferences>();
await preferences.InitializeAsync();
var culture = CultureInfo.GetCultureInfo(await preferences.GetCultureAsync());
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

await host.RunAsync();
