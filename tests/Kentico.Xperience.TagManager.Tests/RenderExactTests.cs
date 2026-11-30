using Kentico.Xperience.TagManager.Rendering;

using NUnit.Framework;

namespace Kentico.Xperience.TagManager.Tests;

[TestFixture]
public class RenderExactTests
{
    private const string VERIFICATION_TAG = "<meta name=\"google-site-verification\" content=\"abc123\" />";


    [Test]
    public void CreateCustomCodeSnippet_RenderExact_KeepsCodeUnchanged()
    {
        var snippet = DefaultChannelCodeSnippetsService.CreateCustomCodeSnippet(
            5, VERIFICATION_TAG, CodeSnippetLocations.HeadBottom, CodeSnippetAdministrationDisplayMode.None, renderExact: true);

        Assert.Multiple(() =>
        {
            Assert.That(snippet.Code, Is.EqualTo(VERIFICATION_TAG));
            Assert.That(snippet.RenderExact, Is.True);
        });
    }


    [Test]
    public void CreateCustomCodeSnippet_NotRenderExact_AddsSnippetIds()
    {
        var snippet = DefaultChannelCodeSnippetsService.CreateCustomCodeSnippet(
            5, VERIFICATION_TAG, CodeSnippetLocations.HeadBottom, CodeSnippetAdministrationDisplayMode.None, renderExact: false);

        Assert.Multiple(() =>
        {
            Assert.That(snippet.Code, Does.Contain("data-snippet-id=\"5\""));
            Assert.That(snippet.RenderExact, Is.False);
        });
    }


    [Test]
    public void GetClientUpdatableCodeSnippets_LeavesOutRenderExactSnippets()
    {
        CodeSnippetDto[] snippets =
        [
            new() { ID = 1, Code = VERIFICATION_TAG, Location = CodeSnippetLocations.HeadBottom, RenderExact = true },
            new() { ID = 2, Code = "<div data-snippet-id=\"2\"></div>", Location = CodeSnippetLocations.BodyBottom },
            new() { ID = 3, Code = "<script data-snippet-id=\"3\"></script>", Location = CodeSnippetLocations.HeadTop },
        ];

        var result = TagManagerController.GetClientUpdatableCodeSnippets(snippets.ToLookup(s => s.Location));

        Assert.That(result.Select(s => s.ID), Is.EquivalentTo(new[] { 2, 3 }));
    }
}
