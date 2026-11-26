using System.Text.Json;

namespace NilNovaLibrary;

public sealed class LibraryService
{
    private readonly List<Book> _books = new();
    private int _nextId = 1;
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "books.json");

    public IReadOnlyList<Book> GetAll() => _books.OrderBy(b => b.Id).ToList();

    public Book Add(string title, string author, string genre, int year)
    {
        var book = new Book
        {
            Id = _nextId++,
            Title = title.Trim(),
            Author = author.Trim(),
            Genre = genre.Trim(),
            Year = year
        };
        _books.Add(book);
        return book;
    }

    public IEnumerable<Book> Search(string query)
    {
        query = query.Trim();
        return _books.Where(b =>
            b.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            b.Author.Contains(query, StringComparison.OrdinalIgnoreCase));
    }

    public bool Delete(int id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book is null) return false;
        _books.Remove(book);
        return true;
    }

    public void Save()
    {
        var json = JsonSerializer.Serialize(_books, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }

    public void Load()
    {
        if (!File.Exists(_filePath)) return;

        try
        {
            var saved = JsonSerializer.Deserialize<List<Book>>(File.ReadAllText(_filePath));
            if (saved is null) return;
            _books.Clear();
            _books.AddRange(saved);
            _nextId = _books.Count == 0 ? 1 : _books.Max(b => b.Id) + 1;
        }
        catch
        {
            // If the data file is damaged, start with an empty collection.
            _books.Clear();
            _nextId = 1;
        }
    }
}
