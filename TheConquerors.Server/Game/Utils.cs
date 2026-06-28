using System.Text;

public class Utils
{
    public static void PrintList<T>(List<T> list)
    {
        StringBuilder stringBuilder = new();
        stringBuilder.Append("[");
        foreach (T item in list)
        {
            stringBuilder.Append(item.ToString() + ",");
        }
        stringBuilder.Append("]");
        Console.WriteLine(stringBuilder);
    }
}