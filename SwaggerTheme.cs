namespace StudioManagement;

// Swagger sayfasını yönetici panelinin renkleriyle gösterir.
public static class SwaggerTheme
{
    public const string Style = """
        <style>
        body { background: #f3f5f5; }
        .swagger-ui, .swagger-ui .info .title, .swagger-ui .opblock-tag, .swagger-ui .btn, .swagger-ui .opblock .opblock-summary-description, .swagger-ui .info p, .swagger-ui label, .swagger-ui table thead tr th { font-family: "Avenir Next", "Segoe UI", system-ui, sans-serif; color: #14181b; }
        .swagger-ui .topbar { background: #14181b; padding: 12px 0; }
        .swagger-ui .topbar .link { visibility: hidden; position: relative; }
        .swagger-ui .topbar .link::after { content: "Forma API"; visibility: visible; position: absolute; left: 0; color: #fff; font: 700 22px "Avenir Next", "Segoe UI", system-ui, sans-serif; }
        .swagger-ui .topbar .download-url-wrapper { display: none; }
        .swagger-ui .wrapper { max-width: 1120px; }
        .swagger-ui .info { margin: 32px 0 20px; }
        .swagger-ui .info .title small, .swagger-ui .info .title small.version-stamp { background: #12734f; }
        .swagger-ui .scheme-container { display: none; }
        .swagger-ui .opblock-tag-section { margin-bottom: 16px; padding: 4px 18px; background: #fff; border: 1px solid #dde1e3; border-radius: 12px; }
        .swagger-ui .opblock-tag { border: 0; font-size: 18px; margin: 0; }
        .swagger-ui .opblock { border-radius: 9px; box-shadow: none; }
        .swagger-ui .opblock .opblock-summary-method { border-radius: 6px; text-shadow: none; }
        .swagger-ui .opblock .opblock-summary-description { font-size: 14px; }
        .swagger-ui .opblock.opblock-get .opblock-summary-method { background: #2a5cab; }
        .swagger-ui .opblock.opblock-post .opblock-summary-method { background: #12734f; }
        .swagger-ui .opblock.opblock-put .opblock-summary-method { background: #8a5d00; }
        .swagger-ui .opblock.opblock-delete .opblock-summary-method { background: #b3261e; }
        .swagger-ui .btn { border-radius: 8px; box-shadow: none; }
        .swagger-ui .btn.execute { background: #12734f; border-color: #12734f; color: #fff; }
        </style>
        """;
}
