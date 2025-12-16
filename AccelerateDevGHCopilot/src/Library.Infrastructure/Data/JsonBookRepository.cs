using Library.ApplicationCore;
using Library.ApplicationCore.Entities;

namespace Library.Infrastructure.Data;

public class JsonBookRepository : IBookRepository
{
    private readonly JsonData _jsonData;

    public JsonBookRepository(JsonData jsonData)
    {
        _jsonData = jsonData;
    }

    public async Task<Book?> SearchBookByTitle(string title)
    {
        await _jsonData.EnsureDataLoaded();

        Book? foundBook = _jsonData.Books!.FirstOrDefault(b => 
            b.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
        
        return foundBook != null ? _jsonData.GetPopulatedBook(foundBook) : null;
    }

    public async Task<List<BookItem>> GetBookItemsByBookId(int bookId)
    {
        await _jsonData.EnsureDataLoaded();

        List<BookItem> bookItems = _jsonData.BookItems!
            .Where(item => item.BookId == bookId)
            .Select(item => _jsonData.GetPopulatedBookItem(item))
            .ToList();
        
        return bookItems;
    }
}
