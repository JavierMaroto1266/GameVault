using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using GameVault.UI;
using System.Net.Http;
using GameVault.UI.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<GameService>();


builder.Services.AddScoped(sp =>
    new HttpClient { BaseAddress = new Uri("http://localhost:5005") });

await builder.Build().RunAsync();
