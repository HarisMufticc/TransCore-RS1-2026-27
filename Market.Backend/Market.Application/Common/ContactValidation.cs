using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Market.Application.Common;

internal static class ContactValidation
{
    public static bool IsEmail(string? input)
    {
        var value = input?.Trim();
        return !string.IsNullOrEmpty(value) && !value.Any(char.IsWhiteSpace)
            && MailAddress.TryCreate(value, out var address) && address.Address == value;
    }

    public static bool IsPhone(string? input)
        => !string.IsNullOrWhiteSpace(input) && input.Any(char.IsAsciiDigit)
            && Regex.IsMatch(input.Trim(), @"^\+?[0-9() ./\-]+$");
}
