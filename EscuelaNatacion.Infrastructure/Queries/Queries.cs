using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Infrastructure.Queries
{
    public static class Queries
    {
        public static string CantidadEstudiantesPorCurso = @"
                        SELECT 
                            C.id_curso AS IdCurso,
                            C.Nombre AS Curso,
                            COUNT(E.id_estudiante) AS TotalEstudiantes
                        FROM Curso C
                        LEFT JOIN Estudiante E ON C.id_curso = E.id_curso
                        GROUP BY C.id_curso, C.Nombre
                        ORDER BY TotalEstudiantes DESC;";

        public static string IngresosEsperadosMensualesPorCurso = @"
                        SELECT 
                            C.id_curso AS IdCurso,
                            C.Nombre AS Curso,
                            C.cuota_mensual AS CuotaMensual,
                            COUNT(E.id_estudiante) AS EstudiantesInscritos,
                            (C.cuota_mensual * COUNT(E.id_estudiante)) AS IngresoMensualEstimado
                        FROM Curso C
                        LEFT JOIN Estudiante E ON C.id_curso = E.id_curso
                        GROUP BY C.id_curso, C.Nombre, C.cuota_mensual
                        ORDER BY IngresoMensualEstimado DESC;";

        public static string EstudiantesActivosPorGenero = @"
                       SELECT 
                            Genero,
                            COUNT(*) AS Total
                        FROM Estudiante
                        WHERE Estado = 1
                        GROUP BY Genero;";

        public static string ResumenEstudiante = @"
                    SELECT 
                        E.id_estudiante AS IdEstudiante,
                        E.nombres + ' ' + E.apellidos AS Estudiante,
                        C.nombre AS Curso,
                        COUNT(DISTINCT N.id_notificacion) AS TotalNotificaciones,
                        COUNT(DISTINCT P.id_pago) AS TotalPagos
                    FROM Estudiante E
                    LEFT JOIN Curso C ON E.id_curso = C.id_curso
                    LEFT JOIN Notificacion N ON N.id_estudiante = E.id_estudiante
                    LEFT JOIN Pago P ON P.id_estudiante = E.id_estudiante
                    GROUP BY 
                        E.id_estudiante,
                        E.nombres,
                        E.apellidos,
                        C.nombre
                    ORDER BY TotalPagos DESC, TotalNotificaciones DESC;
                    ";




        public static string NotificacionesEnviadasPorTipo = @"
                       SELECT 
                        Tipo As Tipo,
                        COUNT(*) AS TotalNotificaciones
                    FROM Notificacion
                    GROUP BY Tipo
                    ORDER BY TotalNotificaciones DESC;";

        public static string EstudiantesConMasNotificacionesEnviadas = @"
                       SELECT 
                        E.id_estudiante AS IdEstudiante,
                        E.Nombres + ' ' + E.Apellidos AS Estudiante,
                        COUNT(N.id_notificacion) AS TotalNotificaciones
                    FROM Notificacion N
                    INNER JOIN Estudiante E ON N.id_estudiante = E.id_estudiante
                    GROUP BY E.id_estudiante, E.Nombres, E.Apellidos
                    ORDER BY TotalNotificaciones DESC;";

        public static string TotalRecaudadoPorMes = @"
                        SELECT 
                            mes_correspondiente AS Mes,
                            SUM(Monto) AS TotalRecaudado
                        FROM Pago
                        GROUP BY mes_correspondiente
                        ORDER BY TotalRecaudado DESC;";

        public static string TotalPagadoPorMetodoDePago = @"
                        SELECT 
                            metodo_pago AS MetodoPago,
                            SUM(Monto) AS TotalPorMetodoDePago,
                            COUNT(*) AS NumeroDePagos
                        FROM Pago
                        GROUP BY metodo_pago
                        ORDER BY TotalPorMetodoDePago DESC;";

        public static string ComparacionDePagos = @"
                                           SELECT
                        C.id_curso AS IdCurso,
                        C.nombre AS Curso,
                        COUNT(E.id_estudiante) AS Inscritos,
                        C.cuota_mensual * COUNT(E.id_estudiante) AS IngresoPotencial,
                        ISNULL(SUM(P.monto), 0) AS IngresoReal,
                        (C.cuota_mensual * COUNT(E.id_estudiante)) - ISNULL(SUM(P.monto), 0) AS Diferencia
                    FROM Curso C
                    LEFT JOIN Estudiante E ON C.id_curso = E.id_curso
                    LEFT JOIN Pago P ON P.id_estudiante = E.id_estudiante
                    GROUP BY C.id_curso, C.nombre, C.cuota_mensual
                    ORDER BY Diferencia DESC;";

        public static string HistorialPagoPorEstudiante = @"
                                        SELECT
                        E.id_estudiante AS IdEstudiante,
                        E.nombres + ' ' + E.apellidos AS Estudiante,
                        P.mes_correspondiente AS Mes,
                        P.monto AS MontoPagado,
                        P.metodo_pago AS MetodoPago
                    FROM Pago P
                    INNER JOIN Estudiante E ON P.id_estudiante = E.id_estudiante
                    ORDER BY IdEstudiante DESC;";

        public static string EstudiantesQueGeneranMasGanancias = @"
                                           SELECT
                        E.id_estudiante AS IdEstudiante,
                        E.nombres + ' ' + E.apellidos AS Estudiante,
                        C.nombre AS Curso,
                        ISNULL(SUM(P.monto), 0) AS TotalPagado
                    FROM Estudiante E
                    LEFT JOIN Curso C ON E.id_curso = C.id_curso
                    LEFT JOIN Pago P ON P.id_estudiante = E.id_estudiante
                    GROUP BY E.id_estudiante, E.nombres, E.apellidos, C.nombre
                    ORDER BY TotalPagado DESC;";

        public static string EstudiantesSinNotificaciones = @"
                                           SELECT
                        E.id_estudiante AS IdEstudiante,
                        E.nombres + ' ' + E.apellidos AS Estudiante,
                        C.nombre AS Curso
                    FROM Estudiante E
                    LEFT JOIN Notificacion N ON E.id_estudiante = N.id_estudiante
                    LEFT JOIN Curso C ON E.id_curso = C.id_curso
                    WHERE N.id_notificacion IS NULL
                    ORDER BY E.nombres, E.apellidos;";


    }
}
