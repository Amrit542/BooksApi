namespace BupaBooksApi
{
    public static class StartupExtensions
    {
        public static void ConfigureServices(this WebApplicationBuilder builder)
        {
            AddSwagger(builder);
        }
        
        public static void AddSwagger(this WebApplicationBuilder builder)
        {
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
        }
    }
}
