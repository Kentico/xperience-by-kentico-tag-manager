namespace Kentico.Xperience.TagManager.Rendering;

public class CodeSnippetDto
{
    public int ID { get; init; }
    public string? Code { get; init; }
    public CodeSnippetLocations Location { get; init; }
    public CodeSnippetAdministrationDisplayMode DisplayMode { get; set; }

    /// <summary>
    /// Indicates that the code is rendered exactly as entered. Such snippets cannot be located in the page,
    /// so they are rendered only by the server and are not added or removed by updateCodeSnippets().
    /// </summary>
    public bool RenderExact { get; init; }
}
