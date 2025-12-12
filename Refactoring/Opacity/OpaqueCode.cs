namespace Refactoring.Opacity.Bad;

/// <summary>
/// BAD EXAMPLE - OPACITY: Hard to understand
/// </summary>
public class DataProcessor
{
    public int Proc(List<int> d)
    {
        int r = 0;
        for (int i = 0; i < d.Count; i++)
        {
            if (d[i] % 2 == 0)
            {
                r += d[i] * 2;
            }
            else
            {
                r += d[i];
            }
        }
        return r;
    }
}