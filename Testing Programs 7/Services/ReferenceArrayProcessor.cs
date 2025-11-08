namespace Testing_Programs_7.Services;

public interface IArrayProcessor
{
    string[] ProcessAllFunctions(int[] array);
    int FindMinAbsolute(int[] array);
    int SumAbsoluteAfterFirstZero(int[] array);
    int[] RearrangeArray(int[] array);
}

public class ReferenceArrayProcessor : IArrayProcessor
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

        int minAbsolute = Math.Abs(array[0]);
        for (int i = 1; i < array.Length; i++)
        {
            int absolute = Math.Abs(array[i]);
            if (absolute < minAbsolute)
            {
                minAbsolute = absolute;
            }
        }

        return minAbsolute;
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

        if (firstZeroIndex == -1 || firstZeroIndex == array.Length - 1)
        {
            return 0;
        }

        int sum = 0;
        for (int i = firstZeroIndex + 1; i < array.Length; i++)
        {
            sum += Math.Abs(array[i]);
        }

        return sum;
    }

    public int[] RearrangeArray(int[] array)
    {
        if (array.Length == 0) return array;

        List<int> evenPositions = new List<int>();
        List<int> oddPositions = new List<int>();

        for (int i = 0; i < array.Length; i++)
        {
            if (i % 2 == 0) // Четные позиции (0, 2, 4, ...)
            {
                evenPositions.Add(array[i]);
            }
            else // Нечетные позиции (1, 3, 5, ...)
            {
                oddPositions.Add(array[i]);
            }
        }

        return evenPositions.Concat(oddPositions).ToArray();
    }
}