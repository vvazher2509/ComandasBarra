using System;
using System.Collections.Generic;
using System.Text;

namespace ComandasBarra.ViewModels
{
    public record Categoria(string Nombre, string Color);

    public class ProductoViewModel : ObservableObject
    {
        public ProductoViewModel(string nombre, decimal precio, Categoria categoria, string archivoImagen)
        {
            Nombre = nombre;
            Precio = precio;
            Categoria = categoria;
            // WPF la convierta en ImageSource al enlazarla haciendo uso del URI pack
            Imagen = $"pack://application:,,,/Assets/Productos/{archivoImagen}";
        }

        public string Nombre { 
            get; 
        }
        public decimal Precio { 
            get; 
        }
        public Categoria Categoria { 
            get; 
        }
        public string Imagen { 
            get; 
        }

        private int _cantidad;
        public int Cantidad
        {
            get 
            {
                return _cantidad;
            } 
            set
            {
                // Si cambió la cantidad, el subtotal de la línea también lo hará
                if (SetProperty(ref _cantidad, value))
                {
                    OnPropertyChanged(nameof(Subtotal));
                }
            }
        }

        public decimal Subtotal
        {
            get
            {
                return Precio * Cantidad;
            }

            // No hay setter porque la cantidad ya lo coordina
        }

        // Esto es para el filtro, hacemos que al filtrar no se quite de la lista, sino que simplemente se oculte
        private bool _visible = true;
        public bool Visible
        {
            get
            {
                return _visible;
            }
            set 
            {
                SetProperty(ref _visible, value);
            }
        }
    }
}
