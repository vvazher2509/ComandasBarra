using ComandasBarra.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows.Input;

namespace ComandasBarra.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        public IReadOnlyList<Categoria> Categorias 
        { 
            get; 
        }
        public ObservableCollection<ProductoViewModel> Productos { get; } = new();
        public ICollectionView Lineas 
        { 
            get; 
        }
        public ObservableCollection<string> Registro { get; } = new();
        public ICommand BuscarCommand 
        { 
            get; 
        }

        private int _comensales = 1;
        public int Comensales 
        {
            get 
            { 
                return _comensales; 
            }
            set 
            { 
                SetProperty(ref _comensales, value); 
            }
        }

        public decimal Total
        {
            get
            {
                decimal total = 0;
                foreach (ProductoViewModel p in Productos)
                    total += p.Subtotal;
                return total;
            }
        }
        public int Unidades
        {
            get
            {
                int unidades = 0;
                foreach (ProductoViewModel p in Productos)
                    unidades += p.Cantidad;
                return unidades;
            }
        }


        // CONSTRUCTOR
        public MainViewModel()
        {
            var bebidas = new Categoria("Bebidas", "#1E88E5");
            var tostadas = new Categoria("Tostadas", "#FB8C00");
            var bocadillos = new Categoria("Bocadillos", "#43A047");
            var dulces = new Categoria("Dulces", "#D81B60");
            Categorias = new List<Categoria> { bebidas, tostadas, bocadillos, dulces };

            // Los datos de los productos van aquí
            Productos.Add(new("Café solo", 1.10m, bebidas, "cafe-solo.jpg"));
            Productos.Add(new("Café con leche", 1.30m, bebidas, "cafe-con-leche.jpg"));
            Productos.Add(new("Chocolate caliente", 1.60m, bebidas, "chocolate-caliente.jpg"));
            Productos.Add(new("Zumo de naranja", 2.00m, bebidas, "zumo-de-naranja.jpg"));
            Productos.Add(new("Agua mineral", 0.80m, bebidas, "agua-mineral.jpg"));
            Productos.Add(new("Tostada con tomate", 1.80m, tostadas, "tostada-con-tomate.jpg"));
            Productos.Add(new("Mollete con aceite", 1.50m, tostadas, "mollete-con-aceite.jpg"));
            Productos.Add(new("Bocadillo de jamón", 3.20m, bocadillos, "bocadillo-de-jamon.jpg"));
            Productos.Add(new("Bocadillo de tortilla", 2.80m, bocadillos, "bocadillo-de-tortilla.jpg"));
            Productos.Add(new("Croissant", 1.20m, dulces, "croissant.jpg"));
            Productos.Add(new("Magdalena", 0.90m, dulces, "magdalena.jpg"));
            Productos.Add(new("Tarta de chocolate", 2.50m, dulces, "tarta-de-chocolate.jpg"));

            // Segunda vista sobre el mismo diccionario filtrado
            Lineas = new ListCollectionView(Productos);
            Lineas.Filter = EstaPedido;

            foreach (var p in Productos)
                p.PropertyChanged += Producto_PropertyChanged;

            BuscarCommand = new RelayCommand(EjecutarBusqueda);
        }

        // FILTRO
        private bool EstaPedido(object o)
        {
            ProductoViewModel producto = (ProductoViewModel)o;
            return producto.Cantidad > 0;
        }

        // CAMBIO DE PRODUCTO
        private void Producto_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(ProductoViewModel.Cantidad)) return;
            Lineas.Refresh(); // Vuelve a aplicar el filtro
            OnPropertyChanged(nameof(Total));
            OnPropertyChanged(nameof(Unidades));
        }

        // EJECUTAR BUSQUEDA
        private void EjecutarBusqueda(object? t)
        {
            Buscar(t as string); // "t" es el texto que manda el CampoBusqueda
        }

        private void Buscar(string? texto)
        {
            if (texto == null) texto = "";
            texto = texto.Trim();

            foreach (ProductoViewModel p in Productos)
            {
                if (texto.Length == 0)
                {
                    p.Visible = true;
                }

                else
                {
                    p.Visible = p.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) || p.Categoria.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase);
                }
            }
        }

        // REGISTROS
        public void RegistrarCambio(ProductoViewModel producto, int anterior, int nuevo)
        {
            string linea = DateTime.Now.ToString("HH:mm") + " ) " + producto.Nombre + ": " + anterior + " -> " + nuevo;
            Registro.Insert(0, linea); // Lo pone arriba de todos los registros
        }

        // COMANDA NUEVA
        public void NuevaComanda()
        {
            foreach (ProductoViewModel p in Productos)
            {
                p.Cantidad = 0; // Vaciamos la comanda, las tarjetas se actualizan por el binding
            } 
            Registro.Clear();
        }

        // PARA LA PERSISTENCIA
        public EstadoComanda CrearEstado()
        {
            EstadoComanda estado = new EstadoComanda();
            estado.Comensales = Comensales;

            foreach (ProductoViewModel p in Productos)
            {
                if (p.Cantidad > 0)
                {
                    estado.Cantidades[p.Nombre] = p.Cantidad; // SOLO LO PEDIDO
                }
            }
            return estado;
        }

        public void AplicarEstado(EstadoComanda? estado)
        {
            if (estado == null) return; // Nada guardado o archivo dañado
            Comensales = Math.Clamp(estado.Comensales, 1, 12); // valores raros los trae al rango válido
            if (estado.Cantidades == null) return; // en caso de que el JSON traiga null

            foreach (ProductoViewModel p in Productos)
            {
                // Checkeo de si está guardado el producto
                if (estado.Cantidades.TryGetValue(p.Nombre, out int cantidad))
                {
                    p.Cantidad = Math.Clamp(cantidad, 0, 20);
                } 
            }
        }
    }
}
