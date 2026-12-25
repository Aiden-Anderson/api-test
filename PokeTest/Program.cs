using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PokeTest;
using PokeTest.Api;
using PokeTest.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHttpClient<IPokeApiClient, PokeApiClient>(client =>
{
    client.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
    client.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddTransient<MatchingService>();
builder.Services.AddTransient<ConsoleApp>();
builder.Services.AddSingleton<TextReader>(Console.In);
builder.Services.AddSingleton<TextWriter>(Console.Out);

using var host = builder.Build();

await host.Services.GetRequiredService<ConsoleApp>().RunAsync();