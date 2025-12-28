using PetCare_App.Data; 
using System.Linq; 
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
using Microsoft.EntityFrameworkCore;

namespace PetCare_App
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ActiveItem.Content = new PetsView();
            
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //bildirim ekranının ana pencereden 500 ms sonra yüklenmesini sağlar
            await System.Threading.Tasks.Task.Delay(500);

            
            CheckForOverdueVaccines();
        }

        
        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            
            RadioButton btn = (RadioButton)sender;
            string tag = btn.Tag.ToString();

            if (tag == "Home")
            {
                ActiveItem.Content = new PetsView();
            }
            else if (tag == "Dashboard")
            {
                ActiveItem.Content = new DashboardView();
            }
            else if (tag == "Contacts")
            {
                ActiveItem.Content = new ContactsView();
            }
            else if (tag == "Settings")
            {
                ActiveItem.Content = new SettingsView();
            }
        }

        
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void CheckForOverdueVaccines()
        {
            using (var context = new AppDbContext())
            {
                
                var overdueList = context.Vaccines
                                         .Include(v => v.Pet) 
                                         .Where(v => v.NextDueDate < System.DateTime.Now)
                                         .ToList();

                
                if (overdueList.Count > 0)
                {
                    
                    StringBuilder message = new StringBuilder();
                    message.AppendLine($"⚠️ You have {overdueList.Count} overdue vaccines!");
                    message.AppendLine("--------------------------------");

                    foreach (var vac in overdueList)
                    {
                        
                        string petName = vac.Pet != null ? vac.Pet.Name : "Unknown Pet";
                        message.AppendLine($"• {petName}: {vac.Name}");
                    }

                    message.AppendLine("--------------------------------");
                    message.AppendLine("Please check the details page.");

                   
                    MessageBox.Show(message.ToString(), "Health Alert", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
    }
}