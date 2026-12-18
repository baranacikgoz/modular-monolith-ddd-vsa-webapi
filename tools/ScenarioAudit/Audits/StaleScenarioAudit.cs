using ScenarioAudit.Input;

namespace ScenarioAudit.Audits;

/// <summary>
///     A committed scenario that no test produces any more. The comparison of a test run only checks the scenarios of tests
///     that ran, so the scenario of a test that was deleted, renamed or stopped acting would stay in the file unseen. A test
///     can act on several entry points, so one test name in several files is no sign of it.
/// </summary>
internal static class StaleScenarioAudit
{
    public static IReadOnlyList<string> Find(IReadOnlyList<RecordFile> files, TestCatalog tests)
    {
        var stale = new List<string>();

        foreach (var file in files)
        {
            var where = $"{file.Project}/{Path.GetFileName(file.Path)}";
            if (!tests.HasProject(file.Project))
            {
                stale.Add($"{where}: the folder {file.Project} has no test project of that name.");
                continue;
            }

            foreach (var scenario in file.Scenarios)
            {
                var test = tests.Find(file.Project, scenario.Test);
                if (test is null)
                {
                    stale.Add($"{where}: '{scenario.Test}' is no test of {file.Project}.");
                }
                else if (!test.MarksAct)
                {
                    stale.Add($"{where}: '{scenario.Test}' no longer marks an act (Act()).");
                }
            }
        }

        return stale;
    }
}
