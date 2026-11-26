using System.Text;
using NilNovaLibrary;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var library = new LibraryService();
library.Load();

while (true)
{
    Console.Clear();
    Ui.Header();
    Ui.Menu();
    Console.Write("\n  انتخاب شما: ");
    string choice = (Console.ReadLine() ?? "").Trim();

    switch (choice)
    {
        case "1":
            AddBook(library);
            break;
        case "2":
            Ui.ShowBooks(library.GetAll());
            Ui.Pause();
            break;
        case "3":
            SearchBook(library);
            break;
        case "4":
            DeleteBook(library);
            break;
        case "5":
            Ui.ShowStatistics(library);
            Ui.Pause();
            break;
        case "0":
            library.Save();
            Ui.Message("اطلاعات کتابخانه ذخیره شد. خداحافظ!", ConsoleColor.Green);
            return;
        default:
            Ui.Message("گزینه نامعتبر است؛ دوباره انتخاب کن.", ConsoleColor.Yellow);
            Ui.Pause();
            break;
    }
}

static void AddBook(LibraryService library)
{
    Console.Clear();
    Ui.Header();
    Ui.Section("افزودن کتاب جدید");
    string title = Ui.ReadRequired("عنوان کتاب: ");
    string author = Ui.ReadRequired("نام نویسنده: ");
    string genre = Ui.ReadRequired("موضوع کتاب: ");
    int year = Ui.ReadInt("سال انتشار (مثلاً 1402): ", 1, 9999);

    var book = library.Add(title, author, genre, year);
    library.Save();
    Ui.Message($"کتاب «{book.Title}» با شناسه {book.Id} ثبت شد.", ConsoleColor.Green);
    Ui.Pause();
}

static void SearchBook(LibraryService library)
{
    Console.Clear();
    Ui.Header();
    Ui.Section("جست‌وجوی کتاب");
    string query = Ui.ReadRequired("عنوان یا نویسنده را وارد کن: ");
    Ui.ShowBooks(library.Search(query));
    Ui.Pause();
}

static void DeleteBook(LibraryService library)
{
    Console.Clear();
    Ui.Header();
    Ui.Section("حذف کتاب");
    int id = Ui.ReadInt("شناسه کتاب: ", 1, int.MaxValue);
    if (library.Delete(id))
    {
        library.Save();
        Ui.Message("کتاب با موفقیت حذف شد.", ConsoleColor.Green);
    }
    else
    {
        Ui.Message("کتابی با این شناسه پیدا نشد.", ConsoleColor.Yellow);
    }
    Ui.Pause();
}
