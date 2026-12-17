using System.Globalization;
using System.Linq;
using DevExpress.AIIntegration.Blazor.Chat;
using Markdig;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.AI;

namespace AIDemo {
    
    static class AGUISharedTemplateHelper {
        static readonly MarkdownPipeline SafeMarkdownPipeline = new MarkdownPipelineBuilder().DisableHtml().Build();
        static readonly CultureInfo CurrencyCulture = CultureInfo.GetCultureInfo("en-US");

        public static string GetText(BlazorChatMessage message) {
            return string.Concat(message.Contents
                .OfType<TextContent>()
                .Select(content => content.Text)
                .Where(text => !string.IsNullOrEmpty(text)));
        }

        public static MarkupString ToHtml(string markdown) {
            return new MarkupString(Markdown.ToHtml(markdown, SafeMarkdownPipeline).Trim());
        }

        public static string FormatCurrency(decimal value) {
            return value.ToString("C", CurrencyCulture);
        }
    }
}
