const string DbFile = "books.db";

if (!File.Exists(DbFile))
{
    Console.WriteLine($"Файл базы '{DbFile}' не найден. Положите его рядом с приложением.");
    return;
}

var repo = new BookRepository(DbFile);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== КОЛЛЕКЦИЯ КНИГ =====");
    Console.WriteLine("1. Полный список (с авторами)");
    Console.WriteLine("2. Сортировка");
    Console.WriteLine("3. Фильтр по жанру");
    Console.WriteLine("4. Книги автора");
    Console.WriteLine("5. Поиск по названию");
    Console.WriteLine("6. Сводка по авторам (GROUP BY)");
    Console.WriteLine("0. Выход");
    Console.Write("Ваш выбор: ");

    var choice = Console.ReadLine()?.Trim();
    try
    {
        switch (choice)
        {
            case "1": ShowAll(repo);        break;
            case "2": ShowSorted(repo);     break;
            case "3": ShowByGenre(repo);    break;
            case "4": ShowByAuthor(repo);   break;
            case "5": ShowSearch(repo);     break;
            case "6": ShowSummary(repo);    break;
            case "0": return;
            default:
                Console.WriteLine("Неверный пункт меню. Введите 0–6.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}

// ---------- обработчики ----------

static void ShowAll(BookRepository repo) =>
    PrintBooks(repo.GetAll());

static void ShowSorted(BookRepository repo)
{
    Console.WriteLine("Поле: title / year / genre / pages / rating / author");
    Console.Write("Поле: ");
    var field = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
    if (field.Length == 0) { Console.WriteLine("Пустое поле."); return; }

    Console.Write("По убыванию? (y/n): ");
    var desc = (Console.ReadLine() ?? "").Trim().ToLowerInvariant() == "y";

    PrintBooks(repo.GetSorted(field, desc));
}

static void ShowByGenre(BookRepository repo)
{
    Console.Write("Жанр: ");
    var genre = (Console.ReadLine() ?? "").Trim();
    if (genre.Length == 0) { Console.WriteLine("Пустое значение."); return; }
    PrintBooks(repo.GetByGenre(genre));
}

static void ShowByAuthor(BookRepository repo)
{
    Console.Write("Автор: ");
    var author = (Console.ReadLine() ?? "").Trim();
    if (author.Length == 0) { Console.WriteLine("Пустое значение."); return; }
    PrintBooks(repo.GetByAuthor(author));
}

static void ShowSearch(BookRepository repo)
{
    Console.Write("Подстрока в названии: ");
    var s = (Console.ReadLine() ?? "").Trim();
    if (s.Length == 0) { Console.WriteLine("Пустая строка."); return; }
    PrintBooks(repo.SearchByTitle(s));
}

static void ShowSummary(BookRepository repo)
{
    var summary = repo.GetAuthorSummary();
    var headers = new[] { "Автор", "Книг", "Всего страниц", "Ср. рейтинг" };
    var rows = summary.Select(x => new[]
    {
        x.AuthorName,
        x.BookCount.ToString(),
        x.TotalPages.ToString(),
        x.AvgRating.ToString("0.00", CultureInfo.InvariantCulture)
    }).ToList();
    TablePrinter.Print(headers, rows);
    OfferExport(headers, rows);
}

// ---------- утилиты ----------

static void PrintBooks(IReadOnlyList<BookWithAuthor> books)
{
    var headers = new[] { "ID", "Название", "Год", "Жанр", "Страниц", "Рейтинг", "Автор", "Страна" };
    var rows = books.Select(b => new[]
    {
        b.Id.ToString(),
        b.Title,
        b.Year.ToString(),
        b.Genre,
        b.Pages.ToString(),
        b.Rating.ToString("0.0", CultureInfo.InvariantCulture),
        b.AuthorName,
        b.AuthorCountry
    }).ToList();
    TablePrinter.Print(headers, rows);
    OfferExport(headers, rows);
}

static void OfferExport(string[] headers, List<string[]> rows)
{
    if (rows.Count == 0) return;
    Console.Write("Экспортировать в CSV? (y/n): ");
    if ((Console.ReadLine() ?? "").Trim().ToLowerInvariant() != "y") return;
    var name = $"books_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
    TablePrinter.ExportCsv(name, headers, rows);
}