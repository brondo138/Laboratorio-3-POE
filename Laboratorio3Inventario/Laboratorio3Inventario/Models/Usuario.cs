using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepoDb.Attributes;

namespace Laboratorio3Inventario.Models
{
    [Map("Usuarios")]
    public class Usuario
    {
        public int Id { get; set; }

        [Map("Usuario")]
        public string NombreUsuario { get; set; }

        public string ContrasenaHash { get; set; }
    }
}
