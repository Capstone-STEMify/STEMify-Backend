using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.SeedWork
{
    public class PagedList<T> 
    {
        private readonly List<T> _items;
        private readonly MetaData _metaData;
        public PagedList(IEnumerable<T> items, long totalItems, int pageNumber, int pageSize)
        {
            _items = new List<T>(items);
            _metaData = new MetaData
            {
                TotalItems = totalItems,
                PageSize = pageSize,
                CurrentPage = pageNumber,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
            };
        }
        public IReadOnlyList<T> Items => _items.AsReadOnly();
        public MetaData MetaData => _metaData;

        //public int PageNumber { get; }
        //public int PageSize { get; }
        //public int TotalCount { get; }
        //public int TotalPages { get; }
        //public bool HasPreviousPage => PageNumber > 1;
        //public bool HasNextPage => PageNumber < TotalPages;
        //public static PagedList<T> ToPagedList(List<T> items, int count, int pageNumber, int pageSize)
        //{
        //    return new PagedList<T>(items, count, pageNumber, pageSize);
        //}
    }
}
