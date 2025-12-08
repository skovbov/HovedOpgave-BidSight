using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BidSight.Web;
using BidSight.Web.Proxies;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddHttpClient<IBidSightProxy, BidSightProxy>(client =>
{
    //TODO Mangler 
    client.BaseAddress = new Uri(builder.Configuration["ApiUrl"]!);
});

await builder.Build().RunAsync();