using Domain.Constants;
using System.Text;
using System.Text.RegularExpressions;

namespace Application.Utils
{
    public static class StringUtils
    {
        public static int GetLevenshteinDistance(string source, string target)
        {
            if (string.IsNullOrEmpty(source)) return target?.Length ?? 0;
            if (string.IsNullOrEmpty(target)) return source.Length;

            int n = source.Length;
            int m = target.Length;
            int[,] d = new int[n + 1, m + 1];

            for (int i = 0; i <= n; d[i, 0] = i++) { }
            for (int j = 0; j <= m; d[0, j] = j++) { }

            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= m; j++)
                {
                    int cost = (target[j - 1] == source[i - 1]) ? 0 : 1;
                    d[i, j] = Math.Min(
                        Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                        d[i - 1, j - 1] + cost);
                }
            }
            return d[n, m];
        }

        public static string GetNormilizedTag(string tag)
        {
            const string AllowedSymbols = "#+.,-_";

            if (string.IsNullOrWhiteSpace(tag))
                return string.Empty;

            var sb = new StringBuilder();

            foreach (var c in tag)
            {
                if (char.IsControl(c))
                    continue;

                if (char.IsLetterOrDigit(c) ||
                    char.IsWhiteSpace(c) ||
                    AllowedSymbols.Contains(c))
                {
                    sb.Append(c);
                }
            }

            var result = Regex.Replace(sb.ToString(), @"\s+", " ").Trim();

            if (string.IsNullOrEmpty(result))
                return string.Empty;

            if (!result.Any(char.IsLetter))
                return string.Empty;

            result = char.ToUpperInvariant(result[0]) +
                     result[1..].ToLowerInvariant();

            return result;
        }

        public static string GetNormilizedTopic(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            text = text.Trim();

            text = Regex.Replace(text, @"\s+", " ");

            return char.ToUpper(text[0]) + text.Substring(1).ToLower();
        }

        public static string GetNormilizedCollocation(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var normalized = Regex.Replace(text.Trim(), @"\s+", " ");

            return char.ToUpperInvariant(normalized[0]) + normalized[1..];
        }

        public static string GetNormalizedName(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var normalized = Regex.Replace(text.Trim(), @"\s+", " ");

            return normalized.Length > 50
                ? normalized[..50].TrimEnd()
                : normalized;
        }

        public static string GetNormalizedUserName(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var normalized = Regex.Replace(text.Trim(), @"[^a-zA-Z0-9_]", "");

            return normalized.Length > UserConstants.MAX_USERNAME_LENGTH
                ? normalized[..UserConstants.MAX_USERNAME_LENGTH]
                : normalized;
        }

        private readonly static int MinWordsInSentence = 4;
        public static bool IsSentence(int wordsCount)
        {
            return wordsCount >= MinWordsInSentence;
        }
    }
}
