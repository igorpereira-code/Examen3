using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities.Queries
{
    [SwaggerSchema("Comparacion de Pagos: Muestra una consulta segun datos especificos")]

    public class ComparacionDePagos
        {
        /// <summary>
        /// Id del curso
        /// </summary>
        [SwaggerSchema("Id del curso")]
        public int IdCurso { get; set; }

        /// <summary>
        /// Nombre del curso
        /// </summary>
        [SwaggerSchema("Nombre del curso")]
        public string Curso { get; set; } = null!;


        /// <summary>
        /// Total de Inscritos a ese curso
        /// </summary>
        [SwaggerSchema("Total de Inscritos a ese curso")]
        public int Inscritos { get; set; }


        /// <summary>
        /// Ingreso potencial segun el total de estuaintes inscritos
        /// </summary>
        [SwaggerSchema("Ingreso potencial segun el total de estuaintes inscritos")]
        public decimal IngresoPotencial { get; set; }
        /// <summary>
        /// Total de ingresos recibidos
        /// </summary>
        [SwaggerSchema("Total de ingresos recibidos")]
        public decimal IngresoReal { get; set; }

        /// <summary>
        /// Diferencia entre el ingreso potencial e ingreso real
        /// </summary>
        [SwaggerSchema("Diferencia entre el ingreso potencial e ingreso real")]
        public decimal Diferencia { get; set; }
        }
   
}
