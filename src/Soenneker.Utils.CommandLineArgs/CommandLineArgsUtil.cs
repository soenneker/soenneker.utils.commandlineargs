using System;
using System.Globalization;
using Soenneker.Culture.English.US;
using System.Runtime.CompilerServices;
using Soenneker.Extensions.String;
using Soenneker.Utils.CommandLineArgs.Abstract;

namespace Soenneker.Utils.CommandLineArgs;

/// <inheritdoc cref="ICommandLineArgsUtil"/>
public sealed class CommandLineArgsUtil : ICommandLineArgsUtil
{
    public string[] Args { get; }

    public ReadOnlySpan<string> AsSpan()
        => Args;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CommandLineArgsUtil(string[]? args = null)
    {
        if (args is not null)
        {
            Args = args;
            return;
        }

        string[] raw = Environment.GetCommandLineArgs();

        if (raw.Length <= 1)
        {
            Args = [];
            return;
        }

        var trimmed = new string[raw.Length - 1];
        Array.Copy(raw, 1, trimmed, 0, trimmed.Length);
        Args = trimmed;
    }

    public bool Contains(string key)
    {
        if (key.IsNullOrEmpty())
            return false;

        string[] args = Args;

        for (int i = 0; i < args.Length; i++)
        {
            if (string.Equals(args[i], key, StringComparison.Ordinal))
                return true;

            if (StartsWithKeyAndEquals(args[i], key))
                return true;
        }

        return false;
    }

    public bool TryGet(string key, out string value)
    {
        if (!TryFind(key, out value, out int start))
            return false;

        if (start != 0)
            value = value[start..];

        return true;
    }

    private bool TryFind(string key, out string value, out int start)
    {
        value = string.Empty;
        start = 0;

        if (key.IsNullOrEmpty())
            return false;

        string[] args = Args;

        for (int i = 0; i < args.Length; i++)
        {
            string current = args[i];

            if (StartsWithKeyAndEquals(current, key))
            {
                value = current;
                start = key.Length + 1;
                return true;
            }

            if (string.Equals(current, key, StringComparison.Ordinal))
            {
                if (i + 1 < args.Length)
                {
                    value = args[i + 1];
                    return true;
                }

                return false;
            }
        }

        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool StartsWithKeyAndEquals(string arg, string key)
    {
        if (arg.Length <= key.Length + 1)
            return false;

        return arg[key.Length] == '=' && arg.StartsWith(key, StringComparison.Ordinal);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryGetBool(string key, out bool value)
    {
        value = false;

        if (!TryFind(key, out string arg, out int start))
            return false;

        ReadOnlySpan<char> text = arg.AsSpan(start);
        value = text.Length switch
        {
            1 => text[0] == '1',
            4 => text.Equals("true", StringComparison.OrdinalIgnoreCase),
            > 4 when char.IsWhiteSpace(text[0]) || char.IsWhiteSpace(text[^1]) => bool.TryParse(text, out bool parsed) && parsed,
            _ => false
        };
        return true;
    }

    public bool TryGetInt(string key, out int value)
    {
        value = 0;
        if (!TryFind(key, out string arg, out int start))
            return false;

        // Preserve ToInt semantics: the return value indicates presence, invalid numbers map to zero.
        ReadOnlySpan<char> text = arg.AsSpan(start);
        if (text.Length == 1 && char.IsAsciiDigit(text[0]))
            value = text[0] - '0';
        else
            int.TryParse(text, NumberStyles.Integer, CultureEnUsCache.Instance, out value);
        return true;
    }
}
