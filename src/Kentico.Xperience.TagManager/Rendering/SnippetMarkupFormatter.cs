using AngleSharp.Dom;
using AngleSharp.Html;

namespace Kentico.Xperience.TagManager.Rendering;

/// <summary>
/// Serializes snippet code like <see cref="HtmlMarkupFormatter"/>, but keeps "&lt;" and "&gt;" in attribute values as entered.
/// </summary>
internal sealed class SnippetMarkupFormatter : HtmlMarkupFormatter
{
    public static new readonly SnippetMarkupFormatter Instance = new();


    // The base formatter escapes every "&", so "&lt;" and "&gt;" in its output can only come from "<" and ">".
    protected override string Attribute(IAttr attr) =>
        base.Attribute(attr)
            .Replace("&lt;", "<", StringComparison.Ordinal)
            .Replace("&gt;", ">", StringComparison.Ordinal);
}
