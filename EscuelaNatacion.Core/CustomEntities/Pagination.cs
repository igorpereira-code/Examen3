using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities
{
    [SwaggerSchema("Entidad Paginacion: Muestra los datos de la paginacion")]

    public class Pagination
    {
        /// <summary>
        /// Total de paginas
        /// </summary>
    [SwaggerSchema("Total de paginas")]
        
        public int TotalCount { get; set; }

        /// <summary>
        /// Tamanio de la pagina
        /// </summary>
    [SwaggerSchema("Tamanio de la pagina")]
        public int PageSize { get; set; }

        /// <summary>
        /// Pagina Actual
        /// </summary>
    [SwaggerSchema("Pagina Actual")]
        public int CurrentPage { get; set; }

        /// <summary>
        /// Total de paginas
        /// </summary>
    [SwaggerSchema("Total de paginas")]
        public int TotalPages { get; set; }

        /// <summary>
        /// Tiene pagina siguiente
        /// </summary>
        [SwaggerSchema("Tiene pagina siguiente")]
        public bool HasNextPage { get; set; }
        /// <summary>
        /// Tiene pagina anterior
        /// </summary>
    [SwaggerSchema("Tiene pagina anterior")]
        public bool HasPreviousPage { get; set; }

        public Pagination()
        {

        }

        public Pagination(PagedList<object> lista)
        {
            TotalCount = lista.TotalCount;
            PageSize = lista.PageSize;
            CurrentPage = lista.CurrentPage;
            TotalPages = lista.TotalPages;
            HasNextPage = lista.HasNextPage;
            HasPreviousPage = lista.HasPreviousPage;
        }
    }
}
