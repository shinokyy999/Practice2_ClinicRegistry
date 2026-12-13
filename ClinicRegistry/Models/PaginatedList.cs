using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Models;

// Список однієї сторінки результатів + дані для навігації (номер сторінки, усього сторінок)
public class PaginatedList<T> : List<T>
{
    public int PageIndex { get; }    // номер поточної сторінки (з 1)
    public int TotalPages { get; }   // скільки всього сторінок
    public int TotalCount { get; }   // скільки всього знайдено записів

    public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
    {
        TotalCount = count;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        PageIndex = pageIndex;
        AddRange(items);
    }

    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;

    // Рахує записи (COUNT) і бере тільки потрібну сторінку (Skip/Take -> OFFSET ... FETCH)
    public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
    {
        int count = await source.CountAsync();
        int totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
        pageIndex = Math.Clamp(pageIndex, 1, totalPages);   // захист від ?pageIndex=999

        var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PaginatedList<T>(items, count, pageIndex, pageSize);
    }
}
