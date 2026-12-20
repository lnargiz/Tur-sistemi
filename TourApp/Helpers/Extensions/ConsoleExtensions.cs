using Service.Helpers.Constants;

namespace TourApp.Helpers.Extensions;

public static class ConsoleExtensions
{
    public static void Show<T>(
        this List<T> items,
        Action<T> print,
        string empty = Messages.Empty)
    {
        if (items.Count == 0)
            Console.WriteLine(empty);

        foreach (T item in items)
            print(item);
    }
}