using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities.Queries
{
    [SwaggerSchema("Ingresos Mensuales Esperados: Muestra una consulta segun datos especificos")]

    public class IngresosMensualesEsperados
    {
        /// <summary>
        /// Id del Curso
        /// </summary>
        [SwaggerSchema(" Id del Curso")]
        public int IdCurso { get; set; }

        /// <summary>
        /// Nombre del Curso
        /// </summary>
        [SwaggerSchema("Nombre del Curso")]
        public string Curso { get; set; }

        /// <summary>
        /// Cuota mensual del Curso
        /// </summary>
        [SwaggerSchema("Cuota mensual del Curso")]
        public decimal CuotaMensual { get; set; }

        /// <summary>
        /// Cantidad de Estudiantes Inscritos
        /// </summary>
        [SwaggerSchema("Cantidad de Estudiantes Inscritos")]
        public int EstudiantesInscritos { get; set; }

        /// <summary>
        /// Ingreso mensual esperado
        /// </summary>
        [SwaggerSchema("Ingreso mensual esperado")]
        public decimal IngresoMensualEstimado { get; set; }
    }
}
