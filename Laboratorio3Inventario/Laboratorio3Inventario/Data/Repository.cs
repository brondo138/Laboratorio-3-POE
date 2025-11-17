using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepoDb;

namespace Laboratorio3Inventario.Data
{
    public class Repository<T> where T : class
    {
        public IEnumerable<T> GetAll()
        {
            using (var connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return connection.QueryAll<T>().ToList();
            }
        }

        public T GetById(int id)
        {
            using (var connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();
                return connection.Query<T>(id).FirstOrDefault();
            }
        }

        public void Insert(T entity)
        {
            using (var connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();
                connection.Insert(entity);
            }
        }

        public void Update(T entity)
        {
            using (var connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();
                connection.Update(entity);
            }
        }

        public void Delete(int id)
        {
            using (var connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();
                connection.Delete<T>(id);
            }
        }
    }
}
