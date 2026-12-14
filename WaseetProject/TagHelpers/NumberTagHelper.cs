using Microsoft.AspNetCore.Razor.TagHelpers;
using WaseetProject.BLL.Common;

namespace WaseetProject.TagHelpers
{
    [HtmlTargetElement("w-num", TagStructure = TagStructure.WithoutEndTag)]
    public sealed class NumberTagHelper : TagHelper
    {
        [HtmlAttributeName("value")]
        public decimal Value { get; set; }

        [HtmlAttributeName("unit")]
        public string? Unit { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", "w-num");
            var full = NumberFormat.Full(Value) + (string.IsNullOrEmpty(Unit) ? "" : " " + Unit);
            if (NumberFormat.IsCompacted(Value))
            {
                output.Attributes.SetAttribute("title", full);
                output.Attributes.SetAttribute("aria-label", full);
            }
            output.Content.SetContent(NumberFormat.Compact(Value));
        }
    }
}
