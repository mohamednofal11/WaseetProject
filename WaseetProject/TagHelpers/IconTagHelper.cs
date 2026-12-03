using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace WaseetProject.TagHelpers
{
    // أيقونة من assets/icons/source-icons.svg
    // الاستخدام: <w-icon name="public-heart" size="20" />
    [HtmlTargetElement("w-icon", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class IconTagHelper : TagHelper
    {
        private static readonly Regex SafeName = new("^[a-z0-9-]+$", RegexOptions.Compiled);

        [HtmlAttributeName("name")]
        public string Name { get; set; } = "";

        [HtmlAttributeName("size")]
        public int? Size { get; set; }

        [ViewContext, HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; } = null!;

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            if (!SafeName.IsMatch(Name))
            {
                output.SuppressOutput();
                return;
            }

            var extraClass = output.Attributes.TryGetAttribute("class", out var existing) ? existing.Value?.ToString() : null;

            output.TagName = "svg";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", string.IsNullOrWhiteSpace(extraClass) ? "w-icon" : "w-icon " + extraClass);
            output.Attributes.SetAttribute("aria-hidden", "true");
            if (Size is { } size)
            {
                output.Attributes.SetAttribute("width", size);
                output.Attributes.SetAttribute("height", size);
            }

            var href = $"{ViewContext.HttpContext.Request.PathBase}/assets/icons/source-icons.svg#{Name}";
            output.Content.SetHtmlContent($"<use href=\"{WebUtility.HtmlEncode(href)}\"></use>");
        }
    }
}
