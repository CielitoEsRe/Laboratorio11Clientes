using Laboratorio11Clientes.Models;
using System.Text.Json;

namespace Laboratorio11Clientes.Services
{
    public class ClienteService
    {
        private readonly string _rutaArchivo = "clientes.json";
        private readonly int _veces = 20;

        public void Guardar(Cliente nuevoCliente)
        {
            List<Cliente> lista = new();
            if (File.Exists(_rutaArchivo))
            {
                var jsonExistente = File.ReadAllText(_rutaArchivo);
                lista = JsonSerializer.Deserialize<List<Cliente>>(jsonExistente) ?? new();
            }


            lista.Add(nuevoCliente);

            var opciones = new JsonSerializerOptions { WriteIndented = true };
            var nuevoJson = JsonSerializer.Serialize(lista, opciones);
            File.WriteAllText(_rutaArchivo, nuevoJson);
        }

     
        public List<Cliente> Leer()
        {
            if (!File.Exists(_rutaArchivo))
                return new List<Cliente>();

  
            try
            {
                var json = File.ReadAllText(_rutaArchivo);



                return JsonSerializer.Deserialize<List<Cliente>>(json) ?? new List<Cliente>();


            }
            catch
            {
                return new List<Cliente>();
            }
        }
    }
}
