using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace ComponentesGC
{
    public partial class SelectorCantidad : UserControl
    {

        // MINIMO
        public static readonly DependencyProperty MinimoProperty = DependencyProperty.Register(
            nameof(Minimo),
            typeof(int),
            typeof(SelectorCantidad),
            new PropertyMetadata(0, OnLimiteChanged),
            ValidarMinimo
            );
        [Category("Selector de cantidad")]
        [Description("Valor más pequeño permitido (No puede ser negativo)")]

        public int Minimo
        {
            get
            {
                return (int)GetValue(MinimoProperty);
            }
            set
            {
                SetValue(MinimoProperty, value);
            }
        }

        private static bool ValidarMinimo(object valor)
        {
            return (int)valor >= 0;
        }

        // MAXIMO
        public static readonly DependencyProperty MaximoProperty = DependencyProperty.Register(
            nameof(Maximo),
            typeof(int),
            typeof(SelectorCantidad),
            new PropertyMetadata(10, OnLimiteChanged),
            ValidarMaximo
            );
        [Category("Selector de cantidad")]
        [Description("Valor más grande permitido")]
        public int Maximo
        {
            get
            {
                return (int)GetValue(MaximoProperty);
            }
            set
            {
                SetValue(MaximoProperty, value);
            }
        }

        private static bool ValidarMaximo(object valor)
        {
            return (int)valor > 0;
        }

        // EN CASO DE QUE SE CAMBIE EL MINIMO O EL MAXIMO
        private static void OnLimiteChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var s = (SelectorCantidad)d;
            s.CoerceValue(ValorProperty);
            s.ActualizarBotones();
        }

        // VALOR
        public static readonly DependencyProperty ValorProperty = DependencyProperty.Register(
            nameof(Valor),
            typeof(int),
            typeof(SelectorCantidad),
            new FrameworkPropertyMetadata(
                0,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnValorChanged,
                CoerceValor
                )
            );
        [Category("Selector de cantidad")]
        [Description("Cantidad actual")]

        public int Valor
        {
            get
            {
                return (int)GetValue(ValorProperty);
            }
            set
            {
                SetValue(ValorProperty, value);
            }
        }

        private static object CoerceValor(DependencyObject d, object valorBase)
        {
            var s = (SelectorCantidad)d;
            int v = (int)valorBase;
            return Math.Max(s.Minimo, Math.Min(v, s.Maximo));
        }

        // EVENTO: CantidadCambiada
        public static readonly RoutedEvent CantidadCambiadaEvent =
            EventManager.RegisterRoutedEvent(
                nameof(CantidadCambiada),
                RoutingStrategy.Bubble,
                typeof(RoutedPropertyChangedEventHandler<int>),
                typeof(SelectorCantidad)
                );

        public event RoutedPropertyChangedEventHandler<int> CantidadCambiada
        {
            add
            {
                AddHandler(CantidadCambiadaEvent, value);
            }
            remove
            {
                RemoveHandler(CantidadCambiadaEvent, value);
            }
        }

        public static void OnValorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var s = (SelectorCantidad)d;
            s.ActualizarBotones();
            s.RaiseEvent(new RoutedPropertyChangedEventArgs<int>(
                (int)e.OldValue,
                (int)e.NewValue,
                CantidadCambiadaEvent
                ));
        }


        // CONSTRUCTOR
        public SelectorCantidad()
        {
            InitializeComponent();
            ActualizarBotones();
        }

        // BOTONES
        private void ActualizarBotones()
        {
            if (btnMenos is null) return;
            btnMenos.IsEnabled = Valor > Minimo;
            btnMas.IsEnabled = Valor < Maximo;
        }

        private void BtnMenos_Click(Object sender, RoutedEventArgs e)
        {
            SetCurrentValue(ValorProperty, Valor - 1);
        }

        private void BtnMas_Click(Object sender, RoutedEventArgs e)
        {
            SetCurrentValue(ValorProperty, Valor + 1);
        }

        public void Reiniciar()
        {
            SetCurrentValue(ValorProperty, Minimo);
        }
    }
}
