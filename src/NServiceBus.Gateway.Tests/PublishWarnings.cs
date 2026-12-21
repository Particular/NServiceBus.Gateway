#nullable enable

namespace NServiceBus.Gateway.Tests;

using System;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

static partial class PublishWarnings
{
    public static string[] FindWarnings(string output) => Find(output, WarningCode());

    public static string[] FindCoreWarnings(string output, params string[] warningCodes) =>
        [.. Find(output, CoreWarning()).Where(line => !GatewayWarning().IsMatch(line) && HasWarningCode(line, warningCodes))];

    public static void AssertNoGatewayWarnings(string output) =>
        Assert.That(FindGatewayWarnings(output), Is.Empty, "The Gateway emitted trim or Native AOT warnings.");

    public static string[] FindGatewayWarnings(string output) => Find(output, GatewayWarning());

    public static string[] FindConsumerWarnings(string output, string[] projectDirectories, params string[] warningCodes)
    {
        var directories = projectDirectories.Select(directory => (
            Path: NormalizePath(directory).TrimEnd('/') + "/",
            Comparison: directory.Contains('\\') ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal)).ToArray();
        return [.. Lines(output).Where(line =>
        {
            var file = WarningFilePath().Match(line);
            if (!file.Success || !HasWarningCode(line, warningCodes))
            {
                return false;
            }

            var path = NormalizePath(file.Groups["path"].Value);
            return directories.Any(directory => path.StartsWith(directory.Path, directory.Comparison));
        }).Distinct()];
    }

    static bool HasWarningCode(string line, string[] warningCodes)
    {
        var warning = WarningCode().Match(line);
        return warning.Success && warningCodes.Contains(warning.Groups["code"].Value, StringComparer.OrdinalIgnoreCase);
    }

    static string[] Find(string output, Regex warning) => [.. Lines(output).Where(line => warning.IsMatch(line)).Distinct()];

    static string[] Lines(string output) => output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

    // On macOS the compiler can resolve the /var symlink in a temporary project path.
    static string NormalizePath(string path) =>
        path.StartsWith("/private/var/", StringComparison.Ordinal) ? path["/private".Length..] : path.Replace('\\', '/');

    [GeneratedRegex(@"warning (?<code>IL\d{4}):", RegexOptions.IgnoreCase)]
    private static partial Regex WarningCode();

    [GeneratedRegex(@"^\s*(?<path>.+?)\(\d+(,\d+)*\): ")]
    private static partial Regex WarningFilePath();

    // ILLink can report a Core member without a source location or attribute it to a source package.
    [GeneratedRegex("""
        (?:
            (?:\bNServiceBus\.Core(?:[/\\]|\.dll\b)|fastexpressioncompiler\.internal\.src|particular\.licensing\.sources)
            .*? warning\s IL[23]\d{3}:
          | ^\s* (?:NServiceBus\.|FastExpressionCompiler\.|Particular\.Licensing\.) .*? :\s*
            (?:(?:Trim|AOT)\s analysis\s)? warning\s IL[23]\d{3}:
          | warning\s IL[23]\d{3}: \s* (?:(?:Method|Field|Type)\s+'?)?
            (?:NServiceBus\.|FastExpressionCompiler\.|Particular\.Licensing\.|Assembly\s 'NServiceBus\.Core')
        )
        """, RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex CoreWarning();

    // Matches Gateway sources and Gateway types, including those in the NServiceBus, Features, and Installation namespaces.
    [GeneratedRegex("""
        (?:
            (?:\bsrc[/\\]NServiceBus\.Gateway[/\\](?!src[/\\])|\bNServiceBus\.Gateway\.dll\b)
            .*? warning\s IL[23]\d{3}:
          | ^\s* (?:NServiceBus\.Gateway\.|NServiceBus\.Features\.Gateway\b|NServiceBus\.Features\.ElevateChecker\b|NServiceBus\.Installation\.GatewayHttpListenerInstaller\b
              |NServiceBus\.(?:GatewayExtensions|GatewaySettings|MessageHandlerContextExtensions|SendOptionsExtensions|RouteToGatewayBehavior|ExceptionExtensions)\b)
            .*? :\s* (?:(?:Trim|AOT)\s analysis\s)? warning\s IL[23]\d{3}:
          | warning\s IL[23]\d{3}: \s* (?:(?:Method|Field|Type)\s+'?)?
            (?:NServiceBus\.Gateway\.|NServiceBus\.Features\.Gateway\b|NServiceBus\.Features\.ElevateChecker\b|NServiceBus\.Installation\.GatewayHttpListenerInstaller\b
              |NServiceBus\.(?:GatewayExtensions|GatewaySettings|MessageHandlerContextExtensions|SendOptionsExtensions|RouteToGatewayBehavior|ExceptionExtensions)\b
              |Assembly\s 'NServiceBus\.Gateway')
        )
        """, RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex GatewayWarning();
}
