using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities
{
    [SwaggerSchema("Entidad PagedList: Muestra los datos de la paginacion")]

    public class PagedList<T> : List<T>
    {
        /// <summary>
        /// Pagina Actual
        /// </summary>
        [SwaggerSchema("Pagina Actual")]
        /// 
        public int CurrentPage { get; set; }
        /// <summary>
        /// Total de paginas
        /// </summary>
        [SwaggerSchema("Total de paginas")]
        public int TotalPages { get; set; }

        /// <summary>
        /// Tamanio de la pagina
        /// </summary>
        [SwaggerSchema("Tamanio de la pagina")]
        public int PageSize { get; set; }

        /// <summary>
        /// Total de paginas
        /// </summary>
        [SwaggerSchema("Total de paginas")]
        public int TotalCount { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
        public int? NextPageNumber => HasNextPage ? CurrentPage + 1 : null;
        public int? PreviousPageNumber => HasPreviousPage ? CurrentPage - 1 : null;

        public PagedList(List<T> items, int count, int pageNumber, int pageSize)
        {
            TotalCount = count;
            PageSize = pageSize;
            CurrentPage = pageNumber;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            AddRange(items);
        }

        public static PagedList<T> Create(IEnumerable<T> source, int pageNumber, int pageSize)
        {
            var count = source.Count();
            var items = source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
            return new PagedList<T>(items, count, pageNumber, pageSize);
        }
    }
}
