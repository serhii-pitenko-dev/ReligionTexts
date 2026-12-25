using System.Globalization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor;
using MudBlazor.Services;
using ReligiousTexts.Web;
using ReligiousTexts.Web.Localization;
using ReligiousTexts.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<ReaderApi>();
// ROADMAP M09 stages 3 and 4: the research panel's and witness pages' requests, shared by every copy of the panel.
builder.Services.AddScoped<ResearchData>();
// The catalogue's tradition list, shared by the navigation and the home page (one request per app load).
builder.Services.AddScoped<TraditionDirectory>();
// The demonstrations' sample providers (INT-03) are not registered: the demonstrations are disabled in the working UI
// (ROADMAP M09 stage 5; Pages/*Demo.razor have no route).
// One instance for the whole app: it holds the theme state that the app bar and the settings page share.
builder.Services.AddSingleton<Preferences>();
// M10 (SRCH-10): a search submitted on a tradition page, carried out once by the search page.
builder.Services.AddSingleton<SearchSubmission>();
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
