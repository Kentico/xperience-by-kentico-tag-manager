using CMS.ContentEngine;
using CMS.DataEngine;
using CMS.DataProtection;

using Kentico.Xperience.Admin.Base.FormAnnotations;
using Kentico.Xperience.Admin.Base.Forms;
using Kentico.Xperience.TagManager.Admin.Components;
using Kentico.Xperience.TagManager.Snippets;

namespace Kentico.Xperience.TagManager.Admin;

internal class CodeSnippetConfigurationModel
{
    [RequiredValidationRule]
    [TextInputComponent(Label = "Name", Order = 0)]
    public string Name { get; set; } = "";

    [RequiredValidationRule]
    [ObjectIdSelectorComponent(objectType: ChannelInfo.OBJECT_TYPE, Label = "Channel", Order = 1, WhereConditionProviderType = typeof(ChannelSelectorWhereConditionProvider))]
    public IEnumerable<int> ChannelIDs { get; set; } = [];

    [RequiredValidationRule]
    [TagManagerSnippetTypeDropdownComponent(Label = "Tag type", Order = 3)]
    public string? TagType { get; set; }

    [CodeEditorComponent(Label = "Code", Order = 4, ExplanationTextAsHtml = true)]
    [VisibleIfEqualTo(nameof(TagType), CustomSnippetFactory.TAG_TYPE_NAME)]
    public string? Code { get; set; }

    [RadioGroupComponent(Label = "Tag location", Order = 5, Options = CodeSnippetExtensions.LocationFormComponentOptions)]
    [VisibleIfEqualTo(nameof(TagType), CustomSnippetFactory.TAG_TYPE_NAME)]
    public string? Location { get; set; }

    [CheckBoxComponent(
        Label = "Render exactly as entered",
        ExplanationText = "Renders the code without any changes, for example for site verification tags. " +
            "Otherwise, a data-snippet-id attribute is added to each top-level HTML element of the code. " +
            "If the tag requires a consent, giving or revoking the consent takes effect on the next page load.",
        Order = 6)]
    [VisibleIfEqualTo(nameof(TagType), CustomSnippetFactory.TAG_TYPE_NAME)]
    public bool RenderExact { get; set; }

    [TextInputComponent(Label = "Tag ID", Order = 4)]
    [VisibleIfNotEqualTo(nameof(TagType), CustomSnippetFactory.TAG_TYPE_NAME)]
    public string? TagIdentifier { get; set; }

    [ObjectIdSelectorComponent(objectType: ConsentInfo.OBJECT_TYPE, Label = "Consent", Order = 7, Placeholder = "No consent needed")]
    public IEnumerable<int> ConsentIDs { get; set; } = [];

    [ObjectIdSelectorComponent(objectType: DataClassInfo.OBJECT_TYPE, Label = "Content types", Order = 8, Placeholder = "All content types", WhereConditionProviderType = typeof(ContentTypeSelectorWhereConditionProvider), MaximumItems = 0)]
    public IEnumerable<int> ContentTypeIDs { get; set; } = [];

    [CheckBoxComponent(Label = "Enable tag rendering", Order = 9)]
    public bool Enable { get; set; } = true;

    [DropDownComponent(Label = "Kentico administration Display Mode", Options = CodeSnippetExtensions.DisplayModeFormComponentOptions, Order = 10)]
    public string DisplayMode { get; set; } = "None";

    public void MapToChannelCodeSnippetInfo(ChannelCodeSnippetItemInfo info)
    {
        info.ChannelCodeSnippetItemChannelId = ChannelIDs.FirstOrDefault();
        info.ChannelCodeSnippetItemConsentId = ConsentIDs.FirstOrDefault();
        info.ChannelCodeSnippetItemLocation = Location;
        info.ChannelCodeSnippetItemType = TagType;
        info.ChannelCodeSnippetItemName = Name;
        info.ChannelCodeSnippetItemIdentifier = TagIdentifier;
        info.ChannelCodeSnippetItemCode = Code;
        info.ChannelCodeSnippetAdministrationDisplayMode = DisplayMode;
        info.ChannelCodeSnippetItemEnable = Enable;
        info.ChannelCodeSnippetItemRenderExact = RenderExact;
    }
}
