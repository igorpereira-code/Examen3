using EscuelaNatacion.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EscuelaNatacion.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IEstudianteRepository EstudianteRepository { get; }
        ICursoRepository CursoRepository { get; }
        INotificacionRepository NotificacionRepository { get; }
        IPagoRepository PagoRepository { get; }

        //IBaseRepository<Estudiante> EstudianteRepository { get; }
        //IBaseRepository<Notificacion> NotificacionRepository { get; }
        //IBaseRepository<Pago> PagoRepository { get; }
        //IBaseRepository<Curso> CursoRepository { get; }
        void SaveChanges();
        Task SaveChangesAsync();

        Task BeginTransaccionAsync();
        Task CommitAsync();
        Task RollbackAsync();

        //Nuevos miembros de Dapper
        IDbConnection? GetDbConnection();
        IDbTransaction? GetDbTransaction();
    }
}
