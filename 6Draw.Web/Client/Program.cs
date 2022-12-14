using _6Draw.Services;
using _6Draw.Web.Client;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Toolbelt.Blazor.Extensions.DependencyInjection;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<IGridPlayedService, HttpGridPlayedService>();
builder.Services.AddScoped<IDrawService, HttpDrawService>();
builder.Services.AddHeadElementHelper();

var app = builder.Build();

await app.RunAsync();
