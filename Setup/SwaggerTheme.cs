namespace StudioManagement.Setup;

// Swagger sayfasını yönetici panelinin renkleriyle gösterir.
public static class SwaggerTheme
{
    public const string Style = """
        <style>
        html:not(.dark-mode) body { background: #f3f5f5; }
        html:not(.dark-mode) .swagger-ui .opblock-tag-section { background: #fff; border-color: #dde1e3; }
        html.dark-mode .swagger-ui .opblock-tag-section { background: #262b2f; border-color: #3a4247; }
        .swagger-ui, .swagger-ui .info .title, .swagger-ui .opblock-tag, .swagger-ui .btn, .swagger-ui .opblock .opblock-summary-description, .swagger-ui .info p, .swagger-ui label, .swagger-ui table thead tr th { font-family: "Avenir Next", "Segoe UI", system-ui, sans-serif; }
        .swagger-ui .topbar { background: #14181b; padding: 12px 0; }
        .swagger-ui .topbar .link { visibility: hidden; position: relative; }
        .swagger-ui .topbar .link::after { content: "Forma API"; visibility: visible; position: absolute; left: 0; color: #fff; font: 700 22px "Avenir Next", "Segoe UI", system-ui, sans-serif; }
        .swagger-ui .topbar .download-url-wrapper { display: none; }
        .swagger-ui .wrapper { max-width: 1120px; }
        .swagger-ui .info { margin: 32px 0 20px; }
        .swagger-ui .info .title small, .swagger-ui .info .title small.version-stamp { background: #12734f; }
        .swagger-ui .scheme-container { display: none; }
        .swagger-ui .opblock-tag-section { margin-bottom: 16px; padding: 4px 18px; border: 1px solid; border-radius: 12px; }
        .swagger-ui .opblock-tag { border: 0; font-size: 18px; margin: 0; }
        .swagger-ui .opblock { border-radius: 9px; box-shadow: none; }
        .swagger-ui .opblock .opblock-summary-method { border-radius: 6px; text-shadow: none; }
        .swagger-ui .opblock .opblock-summary-description { font-size: 14px; }
        html .swagger-ui .opblock.opblock-get .opblock-summary-method { background: #2a5cab; color: #fff; }
        html .swagger-ui .opblock.opblock-post .opblock-summary-method { background: #12734f; color: #fff; }
        html .swagger-ui .opblock.opblock-put .opblock-summary-method { background: #8a5d00; color: #fff; }
        html .swagger-ui .opblock.opblock-delete .opblock-summary-method { background: #b3261e; color: #fff; }
        .swagger-ui .btn { border-radius: 8px; box-shadow: none; }
        .swagger-ui .btn.execute { background: #12734f; border-color: #12734f; color: #fff; }
        </style>
        """;
}
