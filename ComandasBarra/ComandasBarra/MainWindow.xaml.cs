using ComandasBarra.Services;
using ComandasBarra.ViewModels;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ComandasBarra
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _vm = new MainViewModel();
        private bool _registroActivo; // Será falso hasta que la ventana se pinte

        public MainWindow()
        {
            InitializeComponent();
            _vm.AplicarEstado(AlmacenEstado.Cargar()); // Recupera la comanda que estaba en curso si es que la había
            DataContext = _vm;
        }

        // PRIMER PINTADO
        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);
            _registroActivo = true;
        }

        // PERSISTENCIA: GUARDAR AL CERRAR LA VENTANA
        protected override void OnClosing(CancelEventArgs e)
        {
            AlmacenEstado.Guardar(_vm.CrearEstado());
            base.OnClosing(e);
        }

        // MANEJADOR DE LA CARTA
        private void Carta_CantidadCambiada(object sender, RoutedPropertyChangedEventArgs<int> e)
        {
            // Para evitar que se registren cambios hechos en el codigo
            if (!_registroActivo)
            {
                return;
            }

            FrameworkElement? elemento = e.OriginalSource as FrameworkElement;
            if (elemento == null)
            {
                return;
            }

            ProductoViewModel? producto = elemento.DataContext as ProductoViewModel;
            if (producto == null)
            {
                return;
            }

            _vm.RegistrarCambio(producto, e.OldValue, e.NewValue);
        }

        private void NuevaComanda_Click(object sender, RoutedEventArgs e)
        {
            _registroActivo = false; // NO CUENTA POR AHORA
            _vm.NuevaComanda();
            selectorComensales.Reiniciar();
            _registroActivo = true; // AHORA SI CUENTA
        }
    }
}