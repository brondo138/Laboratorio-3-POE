using System;
using System.Security.Cryptography;
using System.Text;

namespace Laboratorio3Inventario.Helpers
{
    public static class Encriptador
    {
        public static string EncriptarClave(string clave)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(clave));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }
    }
}
