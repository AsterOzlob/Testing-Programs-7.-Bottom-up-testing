using Testing_Programs_7.Models;

namespace Testing_Programs_7.Services;

public class BottomUpTester
{
    private readonly ReferenceArrayProcessor _referenceProcessor;
    private readonly FaultyArrayProcessor _faultyProcessor;
    private readonly TerminalModulesDriver _terminalDriver;
    private readonly Cluster12Driver _cluster12Driver;
    private readonly Cluster123Driver _cluster123Driver;

    public BottomUpTester()
    {
        _referenceProcessor = new ReferenceArrayProcessor();
        _faultyProcessor = new FaultyArrayProcessor();
        _terminalDriver = new TerminalModulesDriver();
        _cluster12Driver = new Cluster12Driver();
        _cluster123Driver = new Cluster123Driver();
    }

    public TestResult ExecuteTest(TestData testData)
    {
        var result = new TestResult { TestName = testData.TestName };

        // Этап 1: Тестирование терминальных модулей
        result.TerminalStage = ExecuteStage(
            "Тестирование терминальных модулей",
            _terminalDriver.ProcessAllFunctions(testData.Array),
            _referenceProcessor.ProcessAllFunctions(testData.Array),
            "Каждая функция тестируется отдельно через драйвер"
        );

        // Этап 2: Тестирование кластера 1-2
        result.Cluster1Stage = ExecuteStage(
            "Тестирование кластера 1-2",
            _cluster12Driver.ProcessAllFunctions(testData.Array),
            _referenceProcessor.ProcessAllFunctions(testData.Array),
            "Интеграция функций 1 и 2"
        );

        // Этап 3: Тестирование кластера 1-2-3
        result.Cluster2Stage = ExecuteStage(
            "Тестирование полного кластера",
            _cluster123Driver.ProcessAllFunctions(testData.Array),
            _referenceProcessor.ProcessAllFunctions(testData.Array),
            "Интеграция всех трех функций"
        );

        // Этап 4: Полная система (эталонная)
        result.FullSystemStage = ExecuteStage(
            "Полная система (эталонная)",
            _referenceProcessor.ProcessAllFunctions(testData.Array),
            _referenceProcessor.ProcessAllFunctions(testData.Array),
            "Полная эталонная реализация системы"
        );

        // Финальное сравнение: Эталонные vs Неэталонные
        result.FinalComparison = ExecuteStage(
            "Эталонные vs Неэталонные",
            _faultyProcessor.ProcessAllFunctions(testData.Array),
            _referenceProcessor.ProcessAllFunctions(testData.Array),
            "Сравнение корректной и ошибочной реализаций"
        );

        return result;
    }

    private StageResult ExecuteStage(string stageName, string[] actual, string[] expected, string description)
    {
        bool passed = actual[0] == expected[0] &&
                      actual[1] == expected[1] &&
                      actual[2] == expected[2];

        return new StageResult
        {
            StageName = stageName,
            ActualResults = actual,
            ExpectedResults = expected,
            TestPassed = passed,
            Description = description
        };
    }
}