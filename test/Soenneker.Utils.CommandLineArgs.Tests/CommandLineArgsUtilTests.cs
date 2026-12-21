using Soenneker.Utils.CommandLineArgs.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Utils.CommandLineArgs.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class CommandLineArgsUtilTests : HostedUnitTest
{
    private readonly ICommandLineArgsUtil _util;

    public CommandLineArgsUtilTests(Host host) : base(host)
    {
        _util = Resolve<ICommandLineArgsUtil>(true);
    }

    [Test]
    public void Typed_values_preserve_presence_and_conversion_rules()
    {
        var args = new CommandLineArgsUtil(["--count=-42", "--flag=1", "--bool", " True ", "--invalid=no", "--empty=", "--missing"]);
        if (!args.TryGetInt("--count", out int count) || count != -42 ||
            !args.TryGetBool("--flag", out bool flag) || !flag ||
            !args.TryGetBool("--bool", out bool boolean) || !boolean ||
            !args.TryGetInt("--invalid", out int invalid) || invalid != 0 ||
            args.TryGetInt("--empty", out _) || args.TryGetBool("--missing", out _) ||
            !args.TryGet("--count", out string raw) || raw != "-42")
            throw new System.InvalidOperationException("Unexpected command line value.");
    }

    [Test]
    public void Lookup_preserves_first_match_and_observes_argument_changes()
    {
        var args = new CommandLineArgsUtil(["--foo=", "--FOO", "--food=2", "--foo=3", "--foo", "4", "--flag"]);
        if (!args.Contains("--flag") || args.TryGet("--flag", out _) || args.Contains("--fo") ||
            !args.TryGetInt("--foo", out int first) || first != 3)
            throw new System.InvalidOperationException("Unexpected key match.");

        args.Args[3] = "--bar";
        if (!args.TryGet("--foo", out string value) || value != "4")
            throw new System.InvalidOperationException("Expected the updated argument list.");
    }
}
