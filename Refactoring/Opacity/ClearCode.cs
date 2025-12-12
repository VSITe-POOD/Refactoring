namespace Refactoring.Opacity.Good;

/// <summary>
/// GOOD EXAMPLE - CLARITY: Clear, self-documenting code
/// </summary>
public class DataProcessor
{
    public int CalculateSumWithEvenNumbersDoubled(List<int> numbers)
    {
        int totalSum = 0;

        foreach (int number in numbers)
        {
            bool isEven = number % 2 == 0;
            
            if (isEven)
            {
                totalSum += number * 2;
            }
            else
            {
                totalSum += number;
            }
        }

        return totalSum;
    }

    // Or using LINQ for even more clarity
    public int CalculateSumWithEvenNumbersDoubledLinq(List<int> numbers)
    {
        return numbers.Sum(number => number % 2 == 0 ? number * 2 : number);
    }
}