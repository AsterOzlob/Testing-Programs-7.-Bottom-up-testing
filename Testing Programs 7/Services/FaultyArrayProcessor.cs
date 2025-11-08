namespace Testing_Programs_7.Services;

public class FaultyArrayProcessor : IArrayProcessor
{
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

    public int FindMinAbsolute(int[] array)
    {
        if (array.Length == 0) return 0;

        // ОШИБКА: не берем модуль при сравнении
        int minAbsolute = array[0]; // Должно быть: Math.Abs(array[0])
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i] < minAbsolute) // Должно быть: Math.Abs(array[i]) < minAbsolute
            {
                minAbsolute = array[i];
            }
        }

        return Math.Abs(minAbsolute); // Должно быть: return minAbsolute
    }

    public int SumAbsoluteAfterFirstZero(int[] array)
    {
        int firstZeroIndex = -1;
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] == 0)
            {
                firstZeroIndex = i;
                break;
            }
        }

        // ОШИБКА: не проверяем случай, когда нет нуля
        if (firstZeroIndex == array.Length - 1)
        {
            return 0;
        }

        int sum = 0;
        for (int i = firstZeroIndex + 1; i < array.Length; i++)
        {
            // ОШИБКА: не берем модуль элементов
            sum += array[i]; // Должно быть: sum += Math.Abs(array[i])
        }

        return sum;
    }

    public int[] RearrangeArray(int[] array)
    {
        if (array.Length == 0) return array;

        List<int> evenPositions = new List<int>();
        List<int> oddPositions = new List<int>();

        // ОШИБКА: неправильное определение четных/нечетных позиций
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] % 2 == 0) // Должно быть: if (i % 2 == 0)
            {
                evenPositions.Add(array[i]);
            }
            else
            {
                oddPositions.Add(array[i]);
            }
        }

        return evenPositions.Concat(oddPositions).ToArray();
    }
}