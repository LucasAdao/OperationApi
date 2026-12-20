using Microsoft.EntityFrameworkCore;

namespace FortuneAPI.Models.Pagination
{
    public sealed class PagedList<T>
    {
        private PagedList(IReadOnlyList<T> items, PaginationMetadata metadata)
        {
            Items = items;
            Metadata = metadata;
        }

        public IReadOnlyList<T> Items { get; }
        public PaginationMetadata Metadata { get; }

        public static async Task<PagedList<T>> CreateAsync(IQueryable<T> query, int pageNumber, int pageSize)
        {
            ArgumentNullException.ThrowIfNull(query);

            if (pageNumber < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be greater than zero.");
            }

            if (pageSize < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be greater than zero.");
            }

            var skip = (long)(pageNumber - 1) * pageSize;
            if (skip > int.MaxValue)
            {
                throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number is too large.");
            }

            var totalCount = await query.CountAsync();
            var items = await query.Skip((int)skip).Take(pageSize).ToListAsync();
            var metadata = new PaginationMetadata(pageNumber, pageSize, totalCount);

            return new PagedList<T>(items, metadata);
        }
    }

    public sealed record PaginationMetadata(int PageNumber, int PageSize, int TotalCount)
    {
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPrevious => PageNumber > 1;
        public bool HasNext => PageNumber < TotalPages;
    }
}
