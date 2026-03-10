namespace Common
{
    public class PagedItems<T>
    {
        public PagedItems()
        {
            Items = Enumerable.Empty<T>();
            PageNumber = 0;
            PageSize = 0;
            TotalItems = 0;
        }

        public PagedItems(IEnumerable<T>? items, int pageNumber, int pageSize, int totalItems)
        {
            Items = items ?? Enumerable.Empty<T>();
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalItems = totalItems;
        }

        public IEnumerable<T> Items { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalItems { get; set; }
    }
}
