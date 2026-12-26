using Market.Domain.Entities.Finance;

namespace Market.Application.Modules.Finance;

internal static class CurrencyCodeRules
{
    public static bool IsValid(string code)
        => code.Length == CurrencyEntity.Constraints.CodeLength && code.All(char.IsAsciiLetter);
}
