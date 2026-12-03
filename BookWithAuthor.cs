namespace BookCollection.Repositories;

public sealed class BookRepository
{
    private readonly string _connectionString;

    public BookRepository(string dbPath)
    {
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            Mode = SqliteOpenMode.ReadOnly
        }.ToString();
    }

    private const string BaseQuery = """
        SELECT b.Id, b.Title, b.Year, b.Genre, b.Pages, b.Rating,
               a.Name    AS AuthorName,
               a.Country AS AuthorCountry
        FROM Books b
        JOIN Authors a ON a.Id = b.AuthorId
        """;

    public IReadOnlyList<BookWithAuthor> GetAll()
    {
        using var conn = new SqliteConnection(_connectionString);
        return conn.Query<BookWithAuthor>($"{BaseQuery} ORDER BY b.Title").AsList();
    }

    public IReadOnlyList<BookWithAuthor> GetSorted(string sortField, bool descending)
    {
        var column = sortField switch
        {
            "title"  => "b.Title",
            "year"   => "b.Year",
            "genre"  => "b.Genre",
            "pages"  => "b.Pages",
            "rating" => "b.Rating",
            "author" => "a.Name",
            _ => throw new ArgumentException($"Неизвестное поле сортировки: {sortField}")
        };
        var dir = descending ? "DESC" : "ASC";
        using var conn = new SqliteConnection(_connectionString);
        return conn.Query<BookWithAuthor>($"{BaseQuery} ORDER BY {column} {dir}").AsList();
    }

    public IReadOnlyList<BookWithAuthor> GetByGenre(string genre)
    {
        using var conn = new SqliteConnection(_connectionString);
        return conn.Query<BookWithAuthor>(
            $"{BaseQuery} WHERE b.Genre = @genre COLLATE NOCASE ORDER BY b.Title",
            new { genre }).AsList();
    }

    public IReadOnlyList<BookWithAuthor> GetByAuthor(string author)
    {
        using var conn = new SqliteConnection(_connectionString);
        return conn.Query<BookWithAuthor>(
            $"{BaseQuery} WHERE a.Name = @author COLLATE NOCASE ORDER BY b.Year",
            new { author }).AsList();
    }

    public IReadOnlyList<BookWithAuthor> SearchByTitle(string substring)
    {
        using var conn = new SqliteConnection(_connectionString);
        return conn.Query<BookWithAuthor>(
            $"{BaseQuery} WHERE b.Title LIKE @pattern ORDER BY b.Title",
            new { pattern = $"%{substring}%" }).AsList();
    }

    public IReadOnlyList<AuthorSummary> GetAuthorSummary()
    {
        using var conn = new SqliteConnection(_connectionString);
        const string sql = """
            SELECT a.Name            AS AuthorName,
                   COUNT(*)          AS BookCount,
                   SUM(b.Pages)      AS TotalPages,
                   ROUND(AVG(b.Rating), 2) AS AvgRating
            FROM Books b
            JOIN Authors a ON a.Id = b.AuthorId
            GROUP BY a.Id, a.Name
            ORDER BY BookCount DESC, a.Name
            """;
        return conn.Query<AuthorSummary>(sql).AsList();
    }
}