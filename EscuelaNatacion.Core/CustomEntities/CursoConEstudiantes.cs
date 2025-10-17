using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Core.CustomEntities
{
    public class CursoConEstudiantes
    {
        
        public int IdCurso { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }
        public string? Horario { get; set; }
        public decimal CuotaMensual { get; set; }
        public bool Estado { get; set; }

        // Solo lista de IDs de los estudiantes
        public List<int> EstudiantesIds { get; set; } = new List<int>();
   
    }
}
