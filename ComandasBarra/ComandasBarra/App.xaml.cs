using System.Globalization;
using System.Windows;
using System.Windows.Markup;

namespace ComandasBarra
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Ponemos el idioma en español para que los textos de dinero se vean así -> "12,60 €"
            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage("es-ES"))
                );
            base.OnStartup(e);
        }
    }
}
