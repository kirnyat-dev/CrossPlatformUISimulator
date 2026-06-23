using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Integration.Runners;

public static class Program
{
    public static void Main()
    {
        var runner = new FullLifecycleCapstoneRunner();
        runner.Run();
    }
}
