using Microsoft.Extensions.DependencyInjection;
using PRM.Business.Interfaces.Services;
using PRM.Business.Services.Ai;

namespace PRM.Business.Extensions;

public static class AiServiceCollectionExtensions
{
    public static IServiceCollection AddPrmAiServices(this IServiceCollection services)
    {
        services.AddHttpClient("GeminiLlm", client =>
        {
            client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
            client.Timeout = TimeSpan.FromSeconds(60);
        });
        services.AddHttpClient("GroqLlm", client =>
        {
            client.BaseAddress = new Uri("https://api.groq.com/");
            client.Timeout = TimeSpan.FromSeconds(60);
        });
        services.AddHttpClient("GemmaLlm", client =>
        {
            client.BaseAddress = new Uri("http://164.52.211.238/");
            client.Timeout = TimeSpan.FromSeconds(120);
        });
        services.AddScoped<IAiService, PrmAiService>();
        return services;
    }
}
