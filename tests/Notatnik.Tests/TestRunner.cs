namespace Notatnik.Tests;

/// <summary>
/// Minimalny zestaw asercji i uruchamiania testów bez zewnętrznych bibliotek.
/// </summary>
internal static class TestRunner
{
    public static int RunAll(IEnumerable<(string Name, Action Test)> tests)
    {
        int passed = 0;
        int failed = 0;

        foreach (var (name, test) in tests)
        {
            try
            {
                test();
                passed++;
                Console.WriteLine($"[PASS] {name}");
            }
            catch (Exception ex)
            {
                failed++;
                Console.WriteLine($"[FAIL] {name}: {ex.Message}");
            }
        }

        Console.WriteLine($"Podsumowanie: {passed} zaliczonych, {failed} nieudanych.");
        return failed == 0 ? 0 : 1;
    }

    public static void AssertTrue(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    public static void AssertEqual<T>(T expected, T actual, string message)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"{message} (oczekiwano: '{expected}', otrzymano: '{actual}').");
        }
    }

    public static TException AssertThrows<TException>(Action action, string message)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException ex)
        {
            return ex;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"{message} (oczekiwano {typeof(TException).Name}, rzucono {ex.GetType().Name}: {ex.Message}).");
        }

        throw new InvalidOperationException($"{message} (nie rzucono wyjątku {typeof(TException).Name}).");
    }
}
