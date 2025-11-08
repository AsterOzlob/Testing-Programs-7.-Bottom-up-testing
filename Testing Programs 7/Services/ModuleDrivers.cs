namespace Testing_Programs_7.Services;

// Драйвер для тестирования терминальных модулей
public class TerminalModulesDriver : IArrayProcessor
{
    private readonly ReferenceArrayProcessor _refProcessor = new();

    public string[] ProcessAllFunctions(int[] array)
    {
        // Тестируем каждый модуль отдельно
        var result1 = FindMinAbsolute(array);
        var result2 = SumAbsoluteAfterFirstZero(array);
        var result3 = RearrangeArray(array);

        return new string[]
        {
            $"MinAbs: {result1}",
            $"SumAfterZero: {result2}",
            $"Rearranged: [{string.Join(", ", result3)}]"
        };
    }

    public int FindMinAbsolute(int[] array) => _refProcessor.FindMinAbsolute(array);
    public int SumAbsoluteAfterFirstZero(int[] array) => _refProcessor.SumAbsoluteAfterFirstZero(array);
    public int[] RearrangeArray(int[] array) => _refProcessor.RearrangeArray(array);
}

// Драйвер для тестирования кластера 1-2
public class Cluster12Driver : IArrayProcessor
{
    private readonly ReferenceArrayProcessor _refProcessor = new();

    public string[] ProcessAllFunctions(int[] array)
    {
        var result1 = FindMinAbsolute(array);
        var result2 = SumAbsoluteAfterFirstZero(array);

        // Функция 3 еще не тестируется
        return new string[]
        {
            result1.ToString(),
            result2.ToString(),
            "Кластер 1-2 (функция 3 не тестируется)"
        };
    }

    public int FindMinAbsolute(int[] array) => _refProcessor.FindMinAbsolute(array);
    public int SumAbsoluteAfterFirstZero(int[] array) => _refProcessor.SumAbsoluteAfterFirstZero(array);
    public int[] RearrangeArray(int[] array) => Array.Empty<int>();
}

// Драйвер для тестирования кластера 1-2-3
public class Cluster123Driver : IArrayProcessor
{
    private readonly ReferenceArrayProcessor _refProcessor = new();

    public string[] ProcessAllFunctions(int[] array)
    {
        var result1 = FindMinAbsolute(array);
        var result2 = SumAbsoluteAfterFirstZero(array);
        var result3 = RearrangeArray(array);

        return new string[]
        {
            result1.ToString(),
            result2.ToString(),
            $"[{string.Join(", ", result3)}]"
        };
    }

    public int FindMinAbsolute(int[] array) => _refProcessor.FindMinAbsolute(array);
    public int SumAbsoluteAfterFirstZero(int[] array) => _refProcessor.SumAbsoluteAfterFirstZero(array);
    public int[] RearrangeArray(int[] array) => _refProcessor.RearrangeArray(array);
}