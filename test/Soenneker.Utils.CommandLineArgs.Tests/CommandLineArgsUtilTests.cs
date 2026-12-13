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
}
