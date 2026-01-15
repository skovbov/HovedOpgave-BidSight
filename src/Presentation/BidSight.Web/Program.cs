using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BidSight.Web;
using BidSight.Web.Proxies;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiUrl = builder.Configuration["ApiUrl"];

builder.Services.AddHttpClient<IBidSightProxy, BidSightProxy>(client =>
{
    client.BaseAddress = apiUrl != null
        ? new Uri(apiUrl)
        : new Uri("/api/", UriKind.Relative);
});

await builder.Build().RunAsync();