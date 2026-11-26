namespace NilNovaLibrary;

public sealed class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Genre { get; set; } = "";
    public int Year { get; set; }

    public override string ToString() =>
        $"{Id,-5} | {Title,-24} | {Author,-20} | {Genre,-14} | {Year}";
}
