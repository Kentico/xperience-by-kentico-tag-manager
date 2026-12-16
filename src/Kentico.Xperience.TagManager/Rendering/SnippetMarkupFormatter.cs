using AngleSharp.Dom;
using AngleSharp.Html;

namespace Kentico.Xperience.TagManager.Rendering;

/// <summary>
/// Serializes snippet code like <see cref="HtmlMarkupFormatter"/>, but keeps "&lt;" and "&gt;" in attribute values as entered.
/// </summary>
internal sealed class SnippetMarkupFormatter : HtmlMarkupFormatter
{
    public static new readonly SnippetMarkupFormatter Instance = new();


    // Only the value is changed: it follows its opening quote because quotes inside it are escaped, and every "&" in it is escaped too, so "&lt;" and "&gt;" there can only come from "<" and ">".
    protected override string Attribute(IAttr attr)
    {
        string markup = base.Attribute(attr);
        int valueStart = markup.LastIndexOf('"', markup.Length - 2) + 1;
        string value = markup[valueStart..]
            .Replace("&lt;", "<", StringComparison.Ordinal)
            .Replace("&gt;", ">", StringComparison.Ordinal);

        return markup[..valueStart] + value;
    }
}
