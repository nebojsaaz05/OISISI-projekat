using System.Configuration;
using System.Data;
using System.Windows;

namespace GUI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        // Po uzoru na LocalizationExample (vjezbe 8)
        public void ChangeLanguage(string lang)
        {
            Localization.TranslationSource.Instance.CurrentCulture = new System.Globalization.CultureInfo(lang);
        }
    }

}
