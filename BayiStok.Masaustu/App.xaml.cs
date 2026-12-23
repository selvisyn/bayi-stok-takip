using System.Windows;
using System.Windows.Markup;

namespace BayiStok.Masaustu;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        // Fiyatlar ekranda Türkçe biçimde görünsün: 1.250,00
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage("tr-TR")));

        base.OnStartup(e);
    }
}
