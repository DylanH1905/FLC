using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net;
using System.Text.RegularExpressions;

namespace Client.Helpers
{
    public static class HtmlHelpers
    {
        public static string IsActive(this IHtmlHelper html,
            string controller,
            string action = null)
        {
            var routeData = html.ViewContext.RouteData;

            var currentController = routeData.Values["Controller"]?.ToString();
            var currentAction = routeData.Values["Action"]?.ToString();

            if (currentController == controller &&
                (action == null || currentAction == action))
            {
                return "is-active";
            }

            return "";
        }

        public static string GetPlainText(string? input, int maxLength = 120)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // 1. Remove job attachment blocks if present
            string clean = Regex.Replace(
                input,
                @"<div[^>]*class=['""]job-attachments[^>]*>.*?</div>",
                string.Empty,
                RegexOptions.Singleline | RegexOptions.IgnoreCase
            );

            // 2. Remove all HTML tags
            clean = Regex.Replace(clean, @"<.*?>", string.Empty);

            // 3. Decode HTML entities
            clean = WebUtility.HtmlDecode(clean);

            // 4. Normalize whitespaces
            clean = Regex.Replace(clean, @"\s+", " ").Trim();

            // 5. Truncate
            if (maxLength > 0 && clean.Length > maxLength)
            {
                clean = clean.Substring(0, maxLength).Trim() + "...";
            }

            return clean;
        }
    }
}
