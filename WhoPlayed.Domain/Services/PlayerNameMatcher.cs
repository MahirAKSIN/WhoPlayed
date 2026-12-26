using System.Globalization;
using System.Text;

namespace WhoPlayed.Domain.Services;

public static class PlayerNameMatcher
{
    public static bool Matches(string actualName, string guess)
    {
        var actual = Normalize(actualName);
        var attempt = Normalize(guess);
        if (attempt.Length < 3 || actual.Length == 0)
        {
            return false;
        }

        if (attempt == actual)
        {
            return true;
        }

        var parts = actual.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Any(part => part.Length >= 4 && part == attempt))
        {
            return true;
        }

        var compactActual = actual.Replace(" ", string.Empty);
        var compactAttempt = attempt.Replace(" ", string.Empty);
        return compactAttempt.Length >= 6 && compactAttempt == compactActual;
    }

    public static int[] WordLengths(string actualName)
        => Normalize(actualName)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(part => part.Length)
            .ToArray();

    public static bool MatchesLetter(string actualName, int letterIndex, string letter)
    {
        var letters = LettersOnly(actualName);
        var typed = LettersOnly(letter);
        if (letterIndex < 0 || letterIndex >= letters.Length || typed.Length != 1)
        {
            return false;
        }

        return letters[letterIndex] == typed[0];
    }

    public static bool IsLastLetter(string actualName, int letterIndex)
        => letterIndex == LettersOnly(actualName).Length - 1;

    public static string Normalize(string value)
    {
        var lowered = value.Trim().ToLowerInvariant()
            .Replace('ı', 'i')
            .Replace('ş', 's')
            .Replace('ğ', 'g')
            .Replace('ç', 'c')
            .Replace('ö', 'o')
            .Replace('ü', 'u');

        var decomposed = lowered.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        foreach (var character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsLetterOrDigit(character) || character == ' ')
            {
                builder.Append(character);
            }
        }

        return string.Join(' ', builder.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    private static string LettersOnly(string value)
        => Normalize(value).Replace(" ", string.Empty);
}
