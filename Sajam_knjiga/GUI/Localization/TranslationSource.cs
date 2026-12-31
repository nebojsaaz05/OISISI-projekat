using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Windows.Data;

// Preuzeto sa vjezbi 8 (LocalizationExample, Localization/TranslationSource.cs)
namespace GUI.Localization
{
    public class TranslationSource : INotifyPropertyChanged
    {
        private static readonly TranslationSource instance = new TranslationSource();
        public static TranslationSource Instance
        {
            get { return instance; }
        }

        private readonly ResourceManager resourceManager = GUI.Properties.Resources.ResourceManager;
        private CultureInfo? currentCulture = null;

        public string this[string key]
        {
            get
            {
                string? retVal = this.resourceManager.GetString(key, this.currentCulture);
                return retVal ?? key;
            }
        }

        public CultureInfo? CurrentCulture
        {
            get { return this.currentCulture; }
            set
            {
                if (this.currentCulture != value)
                {
                    this.currentCulture = value;
                    var @event = this.PropertyChanged;
                    if (@event != null)
                    {
                        @event.Invoke(this, new PropertyChangedEventArgs(string.Empty));
                    }
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    public class LocExtension : Binding
    {
        public LocExtension(string name)
            : base("[" + name + "]")
        {
            this.Mode = BindingMode.OneWay;
            this.Source = TranslationSource.Instance;
        }
    }
}