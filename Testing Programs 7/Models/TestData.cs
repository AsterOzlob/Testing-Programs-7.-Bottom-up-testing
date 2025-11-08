namespace Testing_Programs_7.Models;

public class TestData
{
    public string TestName { get; set; } = string.Empty;
    public int[] Array { get; set; } = System.Array.Empty<int>();
}

public class TestResult
{
    public string TestName { get; set; } = string.Empty;
    public StageResult TerminalStage { get; set; } = new(); // Тестирование терминальных модулей
    public StageResult Cluster1Stage { get; set; } = new(); // Тестирование кластера 1-2
    public StageResult Cluster2Stage { get; set; } = new(); // Тестирование кластера 1-2-3
    public StageResult FullSystemStage { get; set; } = new(); // Полная система
    public StageResult FinalComparison { get; set; } = new(); // Эталонные vs Неэталонные
}

public class StageResult
{
    public string StageName { get; set; } = string.Empty;
    public string[] ExpectedResults { get; set; } = Array.Empty<string>();
    public string[] ActualResults { get; set; } = Array.Empty<string>();
    public bool TestPassed { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class TestViewModel
{
    public List<TestResult> TestResults { get; set; } = new();
}