use EscuelaNatacionDB;

--Query 1: Cantidad de estudiantes por curso Curso
SELECT 
    C.id_curso,
    C.Nombre AS Curso,
    COUNT(E.id_estudiante) AS TotalEstudiantes
FROM Curso C
LEFT JOIN Estudiante E ON C.id_curso = E.id_curso
GROUP BY C.id_curso, C.Nombre
ORDER BY TotalEstudiantes DESC;

--Query 2: Ingresos mensuales esperados por curso 
SELECT 
    C.id_curso,
    C.Nombre AS Curso,
    C.cuota_mensual,
    COUNT(E.id_estudiante) AS EstudiantesInscritos,
    (C.cuota_mensual * COUNT(E.id_estudiante)) AS IngresoMensualEstimado
FROM Curso C
LEFT JOIN Estudiante E ON C.id_curso = E.id_curso
GROUP BY C.id_curso, C.Nombre, C.cuota_mensual
ORDER BY IngresoMensualEstimado DESC;
--Query 3:Estudiantes Activos por Genero
SELECT 
    Genero,
    COUNT(*) AS Total
FROM Estudiante
WHERE Estado = 1
GROUP BY Genero;

--Query 4:Estudiantes Inscritos por mes de registro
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

--Query 5:Total de notificaciones enviadas por tipo
SELECT 
    Tipo,
    COUNT(*) AS TotalNotificaciones
FROM Notificacion
GROUP BY Tipo
ORDER BY TotalNotificaciones DESC;

--Query 6:Estudiantes con mayor número de notificaciones recibidas
SELECT 
    E.id_estudiante,
    E.Nombres + ' ' + E.Apellidos AS Estudiante,
    COUNT(N.id_notificacion) AS TotalNotificaciones
FROM Notificacion N
INNER JOIN Estudiante E ON N.id_estudiante = E.id_estudiante
GROUP BY E.id_estudiante, E.Nombres, E.Apellidos
ORDER BY TotalNotificaciones DESC;

--Query 7:Total recaudado por mes
SELECT 
    mes_correspondiente AS Mes,
    SUM(Monto) AS TotalRecaudado
FROM Pago
GROUP BY mes_correspondiente
ORDER BY TotalRecaudado DESC;

--Query 8:Total pagado por método de pago
SELECT 
    metodo_pago,
    SUM(Monto) AS TotalPorMetodoDePago,
    COUNT(*) AS NumeroDePagos
FROM Pago
GROUP BY metodo_pago
ORDER BY TotalPorMetodoDePago DESC;

--Query 9 Comparacion de pagos por curso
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
ORDER BY Diferencia DESC;

--Query 10: Historial de pagos por estudiante
SELECT
    E.id_estudiante AS IdEstudiante,
    E.nombres + ' ' + E.apellidos AS Estudiante,
    P.mes_correspondiente AS Mes,
    P.monto AS MontoPagado,
    P.metodo_pago AS MetodoPago
FROM Pago P
INNER JOIN Estudiante E ON P.id_estudiante = E.id_estudiante
ORDER BY IdEstudiante DESC;

--Query 11: Estudiantes que mas ganancias ingresan
SELECT
    E.id_estudiante AS IdEstudiante,
    E.nombres + ' ' + E.apellidos AS Estudiante,
    C.nombre AS Curso,
    ISNULL(SUM(P.monto), 0) AS TotalPagado
FROM Estudiante E
LEFT JOIN Curso C ON E.id_curso = C.id_curso
LEFT JOIN Pago P ON P.id_estudiante = E.id_estudiante
GROUP BY E.id_estudiante, E.nombres, E.apellidos, C.nombre
ORDER BY TotalPagado DESC;

--Query 12: Estudiantes que nunca recibieron notificaciones
SELECT
    E.id_estudiante AS IdEstudiante,
    E.nombres + ' ' + E.apellidos AS Estudiante,
    C.nombre AS Curso
FROM Estudiante E
LEFT JOIN Notificacion N ON E.id_estudiante = N.id_estudiante
LEFT JOIN Curso C ON E.id_curso = C.id_curso
WHERE N.id_notificacion IS NULL
ORDER BY E.nombres, E.apellidos;




