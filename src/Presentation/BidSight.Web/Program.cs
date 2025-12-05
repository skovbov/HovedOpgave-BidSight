using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BidSight.Web;
using BidSight.Web.Proxies;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

var url = builder.Configuration["services__api__http__0"];

builder.Services.AddHttpClient<BidSightProxy>(client =>
{
    //TODO Mangler 
    client.BaseAddress = new Uri(url!);
});

builder.Services.AddScoped<IBidSightProxy, BidSightProxy>();

await builder.Build().RunAsync();