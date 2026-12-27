using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Common.Tests.Scenarios;

/// <summary>What watches the database of a test host for its log.</summary>
internal sealed class ScenarioDatabaseRecorder
{
    public ScenarioDatabaseRecorder(ScenarioLog log)
    {
        var pending = new ScenarioPending();
        Interceptors =
        [
            new ScenarioSaveInterceptor(log, pending),
            new ScenarioBulkInterceptor(log, pending),
            new ScenarioOutboxInterceptor(log, pending),
            new ScenarioTransactionInterceptor(pending),
            new ScenarioQueryTagInterceptor(log)
        ];
    }

    public IReadOnlyList<IInterceptor> Interceptors { get; }
}
