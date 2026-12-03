using Microsoft.AspNetCore.Html;

namespace Nextudy.Infrastructure;

/// <summary>Inline SVG icons (stroke style), so no icon font or CDN is needed.</summary>
public static class Icons
{
    private static readonly Dictionary<string, string> Paths = new()
    {
        ["calendar"] = "<rect x='3' y='4.5' width='18' height='16' rx='2.5'/><path d='M3 9.5h18M8 2.5v4M16 2.5v4'/>",
        ["clock"] = "<circle cx='12' cy='12' r='9'/><path d='M12 7v5l3 2'/>",
        ["pin"] = "<path d='M12 21s-7-6.2-7-11.5A7 7 0 0 1 19 9.5C19 14.8 12 21 12 21Z'/><circle cx='12' cy='9.5' r='2.5'/>",
        ["users"] = "<circle cx='9' cy='8' r='3.5'/><path d='M2.5 20a6.5 6.5 0 0 1 13 0'/><path d='M16 4.6a3.5 3.5 0 0 1 0 6.8M18 14a6.5 6.5 0 0 1 3.5 6'/>",
        ["book"] = "<path d='M4 4.5A2.5 2.5 0 0 1 6.5 2H20v17H6.5A2.5 2.5 0 0 0 4 21.5v-17Z'/><path d='M4 19.5A2.5 2.5 0 0 1 6.5 17H20'/>",
        ["check"] = "<path d='m5 12.5 4.5 4.5L19 7.5'/>",
        ["bell"] = "<path d='M6 9a6 6 0 1 1 12 0c0 6 2.5 7.5 2.5 7.5h-17S6 15 6 9Z'/><path d='M10 20a2.2 2.2 0 0 0 4 0'/>",
        ["user"] = "<circle cx='12' cy='8' r='4'/><path d='M4 21a8 8 0 0 1 16 0'/>",
        ["exam"] = "<path d='M14 2.5H6.5A2 2 0 0 0 4.5 4.5v15a2 2 0 0 0 2 2h11a2 2 0 0 0 2-2V8Z'/><path d='M14 2.5V8h5.5M8.5 13h7M8.5 17h4'/>",
        ["task"] = "<rect x='3.5' y='3.5' width='17' height='17' rx='3'/><path d='m8 12 3 3 5-6'/>",
        ["alert"] = "<path d='M12 3 2 20.5h20Z'/><path d='M12 10v4.5M12 17.5v.5'/>",
        ["x"] = "<path d='M6 6l12 12M18 6 6 18'/>",
        ["plus"] = "<path d='M12 5v14M5 12h14'/>",
        ["search"] = "<circle cx='11' cy='11' r='7'/><path d='m20 20-4-4'/>",
        ["arrow"] = "<path d='M5 12h14m-6-6 6 6-6 6'/>",
        ["star"] = "<path d='m12 3 2.6 5.6 6.1.7-4.5 4.2 1.2 6L12 16.6 6.6 19.5l1.2-6L3.3 9.3l6.1-.7Z'/>"
    };

    public static IHtmlContent Get(string name, string? cssClass = null) =>
        new HtmlString($"<svg class=\"icon {cssClass}\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\">{(Paths.TryGetValue(name, out var p) ? p : "")}</svg>");
}
