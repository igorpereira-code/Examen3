using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities
{
    [SwaggerSchema("Entidad Curso: Brinda informacion sobre los cursos existentes en la escuela")]
    public class CursoConEstudiantes
    {

        /// <summary>
        /// Id del Curso
        /// </summary>
        [SwaggerSchema("Id del curso")]
        public int IdCurso { get; set; }

        /// <summary>
        /// Nombre del curso
        /// </summary>
        [SwaggerSchema("Nombre del curso")]
        
        public string Nombre { get; set; } = null!;
        /// <summary>
        /// Descripcion del curso
        /// </summary>
        [SwaggerSchema("Descripcion del curso")]
        public string? Descripcion { get; set; }
        /// <summary>
        /// Horario en el que funciona ese horario
        /// </summary>
        [SwaggerSchema("Horario en el que funciona el curso")]
        public string? Horario { get; set; }
        /// <summary>
        /// Cuota mensual que se debe pagar
        /// </summary>
        [SwaggerSchema("Costo mensual del curso")]
        public decimal CuotaMensual { get; set; }

        /// <summary>
        /// Estado del curso, si esta activo o no
        /// </summary>
        [SwaggerSchema("Estado del curso")]
        public bool Estado { get; set; }

        // Solo lista de IDs de los estudiantes
        /// <summary>
        /// Lista de IDs de estudaintes inscritos a ese curso
        /// </summary>
        [SwaggerSchema("Lista de IDs de estudaintes inscritos a ese curso")]
        public List<int> EstudiantesIds { get; set; } = new List<int>();
   
    }
}
