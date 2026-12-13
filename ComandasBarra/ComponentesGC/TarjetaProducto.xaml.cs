using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ComponentesGC
{
    public partial class TarjetaProducto : UserControl
    {
        private const string Grupo = "Tarjeta de producto";

        // NOMBRE
        public static readonly DependencyProperty NombreProperty =
            DependencyProperty.Register(
                nameof(Nombre),
                typeof(string),
                typeof(TarjetaProducto),
                new PropertyMetadata("Producto")
                );
        [Category(Grupo), Description("Nombre del producto mostrado")]

        public string Nombre
        {
            get
            {
                return (string)GetValue(NombreProperty);
            }
            set
            {
                SetValue(NombreProperty, value);
            }
        }

        // PRECIO
        public static readonly DependencyProperty PrecioProperty =
            DependencyProperty.Register(
                nameof(Precio),
                typeof(decimal),
                typeof(TarjetaProducto),
                new PropertyMetadata(0m, OnPrecioOrCantidadChanged),
                ValidarPrecio
                );
        [Category(Grupo), Description("Precio unitario en euros")]

        public decimal Precio
        {
            get
            {
                return (decimal)GetValue(PrecioProperty);
            }
            set
            {
                SetValue(PrecioProperty, value);
            }
        }

        private static bool ValidarPrecio(object valor)
        {
            return (decimal)valor >= 0m;
        }

        // COLOR CATEGORIA

        public static readonly DependencyProperty ColorCategoriaProperty =
            DependencyProperty.Register(
                nameof(ColorCategoria),
                typeof(Brush),
                typeof(TarjetaProducto),
                new PropertyMetadata(Brushes.Gray, OnColorChanged)
                );
        [Category(Grupo), Description("Color de categoría")]

        public Brush ColorCategoria
        {
            get
            {
                return (Brush)GetValue(ColorCategoriaProperty);
            }
            set
            {
                SetValue(ColorCategoriaProperty, value);
            }
        }

        // IMAGEN

        public static readonly DependencyProperty ImagenProperty =
            DependencyProperty.Register(
                nameof(Imagen),
                typeof(ImageSource),
                typeof(TarjetaProducto),
                new PropertyMetadata(null)
                );
        [Category(Grupo), Description("Foto del producto (Sin foto se muestra un fondo default)")]
        public ImageSource Imagen
        {
            get
            {
                return (ImageSource)GetValue(ImagenProperty);
            }
            set
            {
                SetValue(ImagenProperty, value);
            }
        }

        // CANTIDAD

        public static readonly DependencyProperty CantidadProperty =
            DependencyProperty.Register(
                nameof(Cantidad),
                typeof(int),
                typeof(TarjetaProducto),
                new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPrecioOrCantidadChanged)
                );
        [Category(Grupo), Description("Unidades pedidas.")]
        public int Cantidad
        {
            get
            {
                return (int)GetValue(CantidadProperty);
            }
            set
            {
                SetValue(CantidadProperty, value);
            }
        }

        // SUBTOTAL EN SOLO LECTURA

        private static readonly DependencyPropertyKey SubtotalPropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(Subtotal),
                typeof(decimal),
                typeof(TarjetaProducto),
                new PropertyMetadata(0m)
                );

        public static readonly DependencyProperty SubtotalProperty = SubtotalPropertyKey.DependencyProperty;

        [Category(Grupo), Description("Precio × cantidad, solo lectura")]

        public decimal Subtotal
        {
            get
            {
                return (decimal)GetValue(SubtotalProperty);
            }
        }

        // CALLBACKS

        private static void OnPrecioOrCantidadChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var tp = (TarjetaProducto)d;
            tp.SetValue(SubtotalPropertyKey, tp.Precio * tp.Cantidad);
            tp.ActualizarAspecto();
        }

        private static void OnColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((TarjetaProducto)d).ActualizarAspecto();
        }

        // CONSTRUCTOR
        public TarjetaProducto()
        {
            InitializeComponent();
            ActualizarAspecto();
        }

        // CHECK
        private void ActualizarAspecto()
        {
            if (borde is null) return;
            bool pedido = Cantidad > 0;
            borde.BorderBrush = pedido ? ColorCategoria : Brushes.Transparent;
            insignia.Visibility = pedido ? Visibility.Visible : Visibility.Collapsed;
            txtSubtotal.Visibility = insignia.Visibility;
        }
    }
}
