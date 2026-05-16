using RazorLight;

namespace Notifications.Templates;

public class EmailTemplateRenderer
{
    private readonly RazorLightEngine _engine;

    public EmailTemplateRenderer()
    {
        _engine = new RazorLightEngineBuilder()
            .UseFileSystemProject(Path.Combine(AppContext.BaseDirectory, "Templates"))
            .UseMemoryCachingProvider()
            .Build();
    }

    public async Task<string> RenderAsync<T>(string templateName, T model)
    {
        var templatePath = $"Templates/{templateName}.cshtml";
        return await _engine.CompileRenderAsync(templatePath, model);
    }
}
