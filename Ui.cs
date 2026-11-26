namespace NilNovaLibrary;

public static class Ui
{
    public static void Header()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                 NILNOVA  |  کتابخانه‌یار                   ║");
        Console.WriteLine("║             سامانه‌ی ساده‌ی مدیریت کتابخانه               ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        Console.ResetColor();
    }

    public static void Menu()
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("\n  ┌──────────────────── منوی اصلی ────────────────────┐");
        Console.WriteLine("  │  1) افزودن کتاب                                    │");
        Console.WriteLine("  │  2) نمایش همه‌ی کتاب‌ها                            │");
        Console.WriteLine("  │  3) جست‌وجوی کتاب                                  │");
        Console.WriteLine("  │  4) حذف کتاب                                       │");
        Console.WriteLine("  │  5) آمار کتابخانه                                  │");
        Console.WriteLine("  │  0) خروج و ذخیره                                   │");
        Console.WriteLine("  └────────────────────────────────────────────────────┘");
        Console.ResetColor();
    }

    public static void Section(string title)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n  ── {title} ──");
        Console.ResetColor();
    }

    public static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = (Console.ReadLine() ?? "").Trim();
            if (!string.IsNullOrWhiteSpace(value)) return value;
            Message("این فیلد نباید خالی باشد.", ConsoleColor.Yellow);
        }
    }

    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                return value;
            Message($"یک عدد بین {min} و {max} وارد کن.", ConsoleColor.Yellow);
        }
    }

    public static void ShowBooks(IEnumerable<Book> books)
    {
        var list = books.ToList();
        Section("فهرست کتاب‌ها");
        if (list.Count == 0)
        {
            Message("کتابی برای نمایش وجود ندارد.", ConsoleColor.DarkYellow);
            return;
        }

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("  شناسه | عنوان                    | نویسنده             | موضوع          | سال");
        Console.WriteLine("  ──────┼──────────────────────────┼─────────────────────┼────────────────┼──────");
        Console.ResetColor();
        foreach (var book in list)
            Console.WriteLine("  " + book);
        Console.WriteLine($"\n  تعداد نتیجه: {list.Count}");
    }

    public static void ShowStatistics(LibraryService library)
    {
        Console.Clear();
        Header();
        Section("آمار کتابخانه");
        var books = library.GetAll();
        Console.WriteLine($"  تعداد کل کتاب‌ها: {books.Count}");
        if (books.Count > 0)
        {
            Console.WriteLine($"  جدیدترین سال انتشار: {books.Max(b => b.Year)}");
            Console.WriteLine($"  تعداد نویسندگان متفاوت: {books.Select(b => b.Author).Distinct(StringComparer.OrdinalIgnoreCase).Count()}");
        }
        Pause();
    }

    public static void Message(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine("\n  " + text);
        Console.ResetColor();
    }

    public static void Pause()
    {
        Console.Write("\n  برای ادامه Enter بزن...");
        Console.ReadLine();
    }
}
