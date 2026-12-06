namespace WealthAiSandbox.Server
{
    using Microsoft.Extensions.DependencyInjection;
    using WealthAiSandbox.Server.Interfaces.Repositories;
    using WealthAiSandbox.Server.Interfaces.Services;
    using WealthAiSandbox.Server.Repositories;
    using WealthAiSandbox.Server.Services;

    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddProblemDetails();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddMemoryCache();

            // Infrastructure & Helpers
            builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
            builder.Services.AddSingleton<IJsonSerializer, JsonSerializationHelper>();

            // Repositories
            builder.Services.AddScoped<IAssignmentRepository, AssignmentRepository>();
            builder.Services.AddScoped<IEmbeddingVectorRepository, EmbeddingVectorRepository>();

            // External AI Client (Ollama)
            var ollamaBaseUrl = builder.Configuration["Ollama:BaseUrl"] ?? "http://localhost:11434";
            builder.Services.AddHttpClient("OllamaClient", client =>
            {
                client.BaseAddress = new Uri(ollamaBaseUrl);
                client.Timeout = TimeSpan.FromSeconds(60);
            });

            // Domain Services
            builder.Services.AddScoped<IFreeTextParseService, FreeTextParseService>();
            builder.Services.AddScoped<IEmbeddingVectorService, EmbeddingVectorService>();
            builder.Services.AddScoped<IIntentRouterService, IntentRouterService>();

            // Background Tasks
            builder.Services.AddHostedService<EmbeddingStartupService>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Wealth AI Sandbox API v1");
                });
            }
            else
            {
                app.UseExceptionHandler();
            }

            app.UseDefaultFiles();
            app.MapStaticAssets();

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthorization();

            app.MapControllers();
            app.MapFallbackToFile("/index.html");

            app.Run();
        }
    }
}
