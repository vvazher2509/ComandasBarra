using System;
using System.IO;
using System.Text.Json;
using ComandasBarra.Models;
// PATH QUE USARÉ: %LOCALAPPDATA%\ComandasBarra\comanda.json

namespace ComandasBarra.Services
{
    public static class AlmacenEstado
    {
        private static readonly string Ruta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ComandasBarra",
            "comanda.json");

        public static void Guardar(EstadoComanda estado)
        {
            try
            {
                string? carpeta = Path.GetDirectoryName(Ruta);
                if (carpeta != null)
                {
                    Directory.CreateDirectory(carpeta); // SI LA CARPETA NO EXISTE, SE CREA
                }
                string json = JsonSerializer.Serialize(estado);
                File.WriteAllText(Ruta, json);
            }
            catch (Exception)
            {
                // SE CIERRA LA APP SI NO SE PUEDE GUARDAR IGUALMENTE
            }
        }

        public static EstadoComanda? Cargar()
        {
            try
            {
                if (!File.Exists(Ruta))
                {
                    return null; // Si es la primera vez que se carga damos por hecho que no hay nada guardado
                }
                string json = File.ReadAllText(Ruta);
                return JsonSerializer.Deserialize<EstadoComanda>(json);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}