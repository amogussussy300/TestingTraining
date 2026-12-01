using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

string projectRoot = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

async Task main() {

    List<(string, string)>? Pairs = 
        [
        (projectRoot + "\\TestingTraining.Tests", "TestsUnit.trx"), 
        (projectRoot + "\\TestingTraining.E2E", "E2EUnit.trx")
        ];

    Runner runner = new Runner(Pairs);

    string[] arguments =
    {
    " --results-directory TestResults"
    };

    await runner.Run(arguments);
}

await main();