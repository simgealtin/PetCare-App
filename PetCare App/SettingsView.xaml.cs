using System.Windows;
using System.Windows.Controls;
using MaterialDesignThemes.Wpf;

namespace PetCare_App
{
    public partial class SettingsView : UserControl
    {
        public SettingsView()
        {
            InitializeComponent();
        }

        private void ThemeToggle_Click(object sender, RoutedEventArgs e)
        {
            var paletteHelper = new PaletteHelper();
            ITheme theme = paletteHelper.GetTheme();

            // arkaplan rengini değiştirmek içiçn ana pencereye erişim sağlar. 
            var mainWindow = Application.Current.MainWindow;

            if (ThemeToggle.IsChecked == true)
            {
                
                theme.SetBaseTheme(Theme.Dark);

                
                if (mainWindow != null)
                {
                    mainWindow.Background = (System.Windows.Media.SolidColorBrush)new System.Windows.Media.BrushConverter().ConvertFrom("#303030");
                }
            }
            else
            {
                
                theme.SetBaseTheme(Theme.Light);

                
                if (mainWindow != null)
                {
                    mainWindow.Background = (System.Windows.Media.SolidColorBrush)new System.Windows.Media.BrushConverter().ConvertFrom("#FFF8E1");
                }
            }

            paletteHelper.SetTheme(theme);
        }
    }
}