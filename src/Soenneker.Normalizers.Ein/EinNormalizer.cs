using Microsoft.Extensions.Logging;
using Soenneker.Normalizers.Base;
using Soenneker.Normalizers.Ein.Abstract;
using System;

namespace Soenneker.Normalizers.Ein;

/// <inheritdoc cref="IEinNormalizer" />
public sealed class EinNormalizer : BaseNormalizer<string?, string?>, IEinNormalizer
{
    public EinNormalizer(ILogger<EinNormalizer> logger) : base(logger)
    {
    }

    protected override string? NormalizeCore(string? input)
    {
        if (input is null || input.Length is < 9 or > 20)
            return null;

        if (input.Length == 9)
        {
            if (input.AsSpan().ContainsAnyExceptInRange('0', '9'))
                return null;

            return Format(input);
        }

        if (input.Length == 10 && input[2] == '-')
        {
            return char.IsAsciiDigit(input[0]) && char.IsAsciiDigit(input[1]) &&
                   !input.AsSpan(3).ContainsAnyExceptInRange('0', '9') ? input : null;
        }

        Span<char> digits = stackalloc char[9];
        int count = 0;

        foreach (char c in input)
        {
            if (char.IsAsciiDigit(c))
            {
                if ((uint)count >= 9u)
                    return null; // Too many digits
                digits[count++] = c;
            }
        }

        return count == 9 ? Format(digits) : null;
    }

    private static string Format(ReadOnlySpan<char> digits)
    {
        return string.Create(10, digits, static (dst, d) =>
        {
            dst[0] = d[0];
            dst[1] = d[1];
            dst[2] = '-';
            d.Slice(2, 7)
             .CopyTo(dst.Slice(3));
        });
    }
}
