using Kentico.Xperience.TagManager.Rendering;

using NUnit.Framework;

namespace Kentico.Xperience.TagManager.Tests;

[TestFixture]
public class AddSnippetIdsTests
{
    private static string InvokeAddSnippetIds(int snippetId, string codeSnippet) =>
        DefaultChannelCodeSnippetsService.AddSnippetIds(snippetId, codeSnippet);

    [Test]
    public void AddSnippetIds_ShouldNotModifyHtmlComments()
    {
        // Arrange
        int snippetId = 6;
        string input = "<!-- Google Tag Manager -->\n<!-- End Google Tag Manager -->";
        string expected = "<!-- Google Tag Manager -->\n<!-- End Google Tag Manager -->";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldAddAttributeToRegularTags()
    {
        // Arrange
        int snippetId = 6;
        string input = "<script>alert('test');</script>";
        string expected = "<script data-snippet-id=\"6\">alert('test');</script>";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldAddAttributeToDiv()
    {
        // Arrange
        int snippetId = 6;
        string input = "<div class=\"container\"></div>";
        string expected = "<div class=\"container\" data-snippet-id=\"6\"></div>";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldHandleMixedContent()
    {
        // Arrange
        int snippetId = 6;
        string input = @"<!-- Google Tag Manager -->
<script>
(function(w,d,s,l,i){w[l]=w[l]||[];w[l].push({'gtm.start':
new Date().getTime(),event:'gtm.js'});var f=d.getElementsByTagName(s)[0],
j=d.createElement(s),dl=l!='dataLayer'?'&l='+l:'';j.async=true;j.src=
'https://www.googletagmanager.com/gtm.js?id='+i+dl;f.parentNode.insertBefore(j,f);
})(window,document,'script','dataLayer','GTM-XXXX');
</script>
<!-- End Google Tag Manager -->";
        string expected = input.ReplaceLineEndings("\n").Replace("<script>", "<script data-snippet-id=\"6\">");

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldNotModifyClosingTags()
    {
        // Arrange
        int snippetId = 6;
        string input = "<div></div>";
        string expected = "<div data-snippet-id=\"6\"></div>";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldHandleSelfClosingTags()
    {
        // Arrange
        int snippetId = 6;
        string input = "<img src=\"test.jpg\" />";
        string expected = "<img src=\"test.jpg\" data-snippet-id=\"6\">";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldHandleMultilineComments()
    {
        // Arrange
        int snippetId = 6;
        string input = "<!-- This is a\nmultiline comment\nthat should not be modified -->";
        string expected = "<!-- This is a\nmultiline comment\nthat should not be modified -->";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldHandleNestedComments()
    {
        // Arrange
        int snippetId = 6;
        string input = "<!-- Comment 1 --><div><!-- Comment 2 --></div><!-- Comment 3 -->";
        string expected = "<!-- Comment 1 --><div data-snippet-id=\"6\"><!-- Comment 2 --></div><!-- Comment 3 -->";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldDropDoctype()
    {
        // Arrange
        int snippetId = 6;
        string input = "<!DOCTYPE html>";
        string expected = string.Empty;

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldNotModifyConditionalComments()
    {
        // Arrange
        int snippetId = 6;
        string input = "<!--[if IE]><script src=\"ie.js\"></script><![endif]-->";
        string expected = "<!--[if IE]><script src=\"ie.js\"></script><![endif]-->";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldNotModifyScriptContent()
    {
        // Arrange
        int snippetId = 6;
        string input = "<script>if (a < b && c > d) { el.innerHTML = '<div class=\"x\">'; }</script>";
        string expected = "<script data-snippet-id=\"6\">if (a < b && c > d) { el.innerHTML = '<div class=\"x\">'; }</script>";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldNotModifyJsonContent()
    {
        // Arrange
        int snippetId = 6;
        string input = "<script type=\"application/ld+json\">{\"description\":\"<b>bold</b>\"}</script>";
        string expected = "<script type=\"application/ld+json\" data-snippet-id=\"6\">{\"description\":\"<b>bold</b>\"}</script>";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldNotModifyAttributeValues()
    {
        // Arrange
        int snippetId = 6;
        string input = "<div title=\"a > b\" data-template=\"<span>\"></div>";
        string expected = "<div title=\"a > b\" data-template=\"<span>\" data-snippet-id=\"6\"></div>";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldKeepAmpersandsAndQuotesInAttributeValuesEscaped()
    {
        // Arrange
        int snippetId = 6;
        string input = "<div title=\"&quot;a&quot; &amp; b\"></div>";
        string expected = "<div title=\"&quot;a&quot; &amp; b\" data-snippet-id=\"6\"></div>";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldKeepEscapedCharactersInAttributeNames()
    {
        // Arrange
        int snippetId = 6;
        string input = "<div class=\"a\"&gt;></div>";
        string expected = "<div class=\"a\" &gt;=\"\" data-snippet-id=\"6\"></div>";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldOnlyMarkTopLevelElements()
    {
        // Arrange
        int snippetId = 6;
        string input = "<noscript><iframe src=\"https://example.com\"></iframe></noscript><div><span>x</span></div>";
        string expected = "<noscript data-snippet-id=\"6\"><iframe src=\"https://example.com\"></iframe></noscript><div data-snippet-id=\"6\"><span>x</span></div>";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldMarkSvgElements()
    {
        // Arrange
        int snippetId = 6;
        string input = "<svg viewBox=\"0 0 1 1\"><path d=\"M0\"></path></svg>";
        string expected = "<svg viewBox=\"0 0 1 1\" data-snippet-id=\"6\"><path d=\"M0\"></path></svg>";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldNormalizeMarkup()
    {
        // Arrange
        int snippetId = 6;
        string input = "text\r\n  <META name=a>\r\n<br/><img src='t.jpg?a=1&b=2'>";
        string expected = "text\n  <meta name=\"a\" data-snippet-id=\"6\">\n<br data-snippet-id=\"6\"><img src=\"t.jpg?a=1&amp;b=2\" data-snippet-id=\"6\">";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldMarkElementsCreatedFromOtherTags()
    {
        // Arrange
        int snippetId = 6;
        string input = "<image src=\"a.png\"></br>";
        string expected = "<img src=\"a.png\" data-snippet-id=\"6\"><br data-snippet-id=\"6\">";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AddSnippetIds_ShouldEscapeTextWithoutElements()
    {
        // Arrange
        int snippetId = 6;
        string input = "a < b > c";
        string expected = "a &lt; b &gt; c";

        // Act
        string result = InvokeAddSnippetIds(snippetId, input);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }
}
