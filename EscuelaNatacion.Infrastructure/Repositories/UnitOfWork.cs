using EscuelaNatacion.Core.Interfaces;
using EscuelaNatacion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscuelaNatacion.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TaskManagerContext _context;
        public readonly IEstudianteRepository? _estudianteRepository;
        public readonly ICursoRepository? _cursoRepository;
        public readonly INotificacionRepository? _notificacionRepository;
        public readonly IPagoRepository? _pagoRepository;
        // public readonly IBaseRepository<Estudiante>? _estudianteRepository;
        //public readonly IBaseRepository<Curso>? _cursoRepository;
        //public readonly IBaseRepository<Notificacion>? _notificacionRepository;
        //public readonly IBaseRepository<Pago>? _pagoRepository;
        public readonly IDapperContext _dapper;

        private IDbContextTransaction? _efTransaction;

        public UnitOfWork(TaskManagerContext context, IDapperContext dapper)
        {
            _context = context;
            _dapper = dapper;
        }

        public IEstudianteRepository EstudianteRepository =>
            _estudianteRepository ?? new EstudianteRepository(_context, _dapper);
        public ICursoRepository CursoRepository =>
           _cursoRepository ?? new CursoRepository(_context, _dapper);
        public INotificacionRepository NotificacionRepository =>
           _notificacionRepository ?? new NotificacionRepository(_context, _dapper);
        public IPagoRepository PagoRepository =>
           _pagoRepository ?? new PagoRepository(_context, _dapper);

        /* public IBaseRepository<Estudiante> EstudianteRepository =>
            _estudianteRepository ?? new BaseRepository<Estudiante>(_context);*/
        /* public IBaseRepository<Curso> CursoRepository =>
            _cursoRepository ?? new BaseRepository<Curso>(_context);
         public IBaseRepository<Notificacion> NotificacionRepository =>
            _notificacionRepository ?? new BaseRepository<Notificacion>(_context);
         public IBaseRepository<Pago> PagoRepository =>
            _pagoRepository ?? new BaseRepository<Pago>(_context);*/


        public void Dispose()
        {
            if (_context != null)
            {
                _efTransaction?.Dispose();
                _context.Dispose();
            }
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task BeginTransaccionAsync()
        {
            if (_efTransaction == null)
            {
                _efTransaction = await _context.Database.BeginTransactionAsync();

                //Registrar coneccion/tx DapperContext
                var conn = _context.Database.GetDbConnection();
                var tx = _efTransaction.GetDbTransaction();
                _dapper.SetAmbientConnection(conn, tx);
            }
        }

        public async Task CommitAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                if (_efTransaction != null)
                {
                    await _efTransaction.CommitAsync();
                    _efTransaction.Dispose();
                    _efTransaction = null;
                }
            }
            finally
            {
                _dapper.ClearAmbientConnection();
            }
        }

        public async Task RollbackAsync()
        {
            if (_efTransaction != null)
            {
                await _efTransaction.RollbackAsync();
                _efTransaction.Dispose();
                _efTransaction = null;
            }

            _dapper.ClearAmbientConnection();
        }

        public IDbConnection? GetDbConnection()
        {
            //Retornar la coneccion subyacente del DbContext
            return _context.Database.GetDbConnection();
        }

        public IDbTransaction? GetDbTransaction()
        {
            return _efTransaction?.GetDbTransaction();
        }
    }
}
