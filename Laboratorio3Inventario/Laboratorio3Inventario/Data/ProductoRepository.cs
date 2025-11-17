using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepoDb;
using Microsoft.Data.SqlClient;
using Laboratorio3Inventario.Models;

namespace Laboratorio3Inventario.Data
{
    public class ProductoRepository
    {
        public void Insertar(Producto producto)
        {
            using (var connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();
                connection.Insert(producto);
            }
        }

        public List<Producto> ObtenerTodos()
        {
            using (var connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return connection.QueryAll<Producto>().ToList();
            }
        }

        public void Actualizar(Producto producto)
        {
            using (var connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();
                connection.Update(producto);
            }
        }

        public void Eliminar(int id)
        {
            using (var connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();
                connection.Delete<Producto>(id);
            }
        }
    }
}