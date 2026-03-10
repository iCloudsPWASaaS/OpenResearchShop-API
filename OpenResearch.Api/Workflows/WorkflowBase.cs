using Common;

namespace OpenResearch.Api.Workflows
{
    public abstract class WorkflowBase<T> where T : class
    {
        protected static PagedItems<T> GetPagedItems(IEnumerable<T>? items, int pageNumber, int pageSize)
        {
            if (items == null || !items.Any())
            {
                return new PagedItems<T>();
            }

            var totalItems = items.Count();

            var pagedItems = items
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);

            return new PagedItems<T>(pagedItems, pageNumber, pageSize, totalItems);
        }
    }
}
