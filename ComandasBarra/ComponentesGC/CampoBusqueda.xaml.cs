using System;
using System.Collections.Generic;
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

namespace ComponentesGC
{
    public partial class CampoBusqueda : UserControl
    {
        // TEXTO
        public static readonly DependencyProperty TextoProperty =
            DependencyProperty.Register(
                nameof(Texto), 
                typeof(string), 
                typeof(CampoBusqueda),
                new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnTextoChanged)
                );

        public string Texto
        {
            get => (string)GetValue(TextoProperty);
            set => SetValue(TextoProperty, value);
        }

        // TEXTO DE AYUDA
        public static readonly DependencyProperty MarcadorProperty =
            DependencyProperty.Register(
                nameof(Marcador), 
                typeof(string), 
                typeof(CampoBusqueda),
                new PropertyMetadata("Buscar..."));

        public string Marcador
        {
            get => (string)GetValue(MarcadorProperty);
            set => SetValue(MarcadorProperty, value);
        }

        // COMANDO
        public static readonly DependencyProperty BuscarCommandProperty =
            DependencyProperty.Register(
                nameof(BuscarCommand), 
                typeof(ICommand), 
                typeof(CampoBusqueda),
                new PropertyMetadata(null)
                );

        public ICommand BuscarCommand
        {
            get => (ICommand)GetValue(BuscarCommandProperty);
            set => SetValue(BuscarCommandProperty, value);
        }

        public CampoBusqueda()
        {
            InitializeComponent();
        }

        // Al cambiar el texto el marcador es visible solo si la caja está vacía
        private static void OnTextoChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var c = (CampoBusqueda)d;
            c.marcador.Visibility = string.IsNullOrEmpty(c.Texto) ? Visibility.Visible : Visibility.Collapsed;
        }

        // Al pulsar enter se ejecuta el comando pasándole el texto
        private void Caja_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                BuscarCommand?.Execute(Texto);
            }
            // ? >> por si no se ha enlazado un comando
        }
    }
}