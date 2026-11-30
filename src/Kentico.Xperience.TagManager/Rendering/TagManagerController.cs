using System.Text.Json;
using System.Text.Json.Serialization;

using CMS.ContactManagement;

using Microsoft.AspNetCore.Mvc;

namespace Kentico.Xperience.TagManager.Rendering;

[ApiController]
[Route("/kentico.tagmanager/[action]")]
public sealed class TagManagerController : Controller
{
    private readonly IChannelCodeSnippetsService channelCodeSnippetsContext;

    public TagManagerController(IChannelCodeSnippetsService channelCodeSnippetsContext) => this.channelCodeSnippetsContext = channelCodeSnippetsContext;

    private static readonly JsonSerializerOptions jsonSerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>
    /// Returns the current collection of consented tags that the client script can add to and remove from the page.
    /// Tags rendered exactly as entered are left out, because the script cannot locate them in the page.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<IActionResult> GetConsentedTags()
    {
        var codeSnippets = await channelCodeSnippetsContext.GetConsentedCodeSnippets(ContactManagementContext.CurrentContact);

        return Json(GetClientUpdatableCodeSnippets(codeSnippets), jsonSerializerOptions);
    }


    internal static CodeSnippetDto[] GetClientUpdatableCodeSnippets(ILookup<CodeSnippetLocations, CodeSnippetDto> codeSnippets) =>
        codeSnippets.SelectMany(s => s).Where(s => !s.RenderExact).ToArray();
}
