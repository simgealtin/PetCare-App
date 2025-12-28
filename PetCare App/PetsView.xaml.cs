using PetCare_App.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PetCare_App
{
    
    // PetsView.xaml etkileşim mantığı
    
    public partial class PetsView : UserControl
    {
        public PetsView()
        {
            InitializeComponent();
            try
            {
                LoadPets();
            }
            catch (System.Exception ex)
            {
                
                MessageBox.Show("Error loading pets: " + ex.Message + "\n\n" + ex.InnerException?.Message);
            }
        }

        public void LoadPets()
        {
            using (var context = new AppDbContext())
            {
                
                var pets = context.Pets.ToList();

               
                PetsListControl.ItemsSource = pets;
            }
        }

        private void DeletePet_Click(object sender, RoutedEventArgs e)
        {
            
            Button btn = (Button)sender;
            int petId = (int)btn.Tag;

            
            MessageBoxResult result = MessageBox.Show("Are you sure you want to delete this pet?", "Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                
                using (var context = new Data.AppDbContext())
                {
                    var petToDelete = context.Pets.Find(petId);
                    if (petToDelete != null)
                    {
                        context.Pets.Remove(petToDelete);
                        context.SaveChanges();
                    }
                }

                
                LoadPets();
            }
        }

        private void OpenPetDetails_Click(object sender, RoutedEventArgs e)
        {
            
            Button btn = (Button)sender;
            int petId = (int)btn.Tag;

            
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.ActiveItem.Content = new PetDetailsView(petId);
        }
        private void OpenGuide_Click(object sender, RoutedEventArgs e)
        {
            FoodGuideWindow guide = new FoodGuideWindow();
            guide.Show();
        }
        private void AddPetButton_Click(object sender, RoutedEventArgs e)
        {
            
            AddPetWindow addWindow = new AddPetWindow();
            addWindow.ShowDialog();

            LoadPets();
        }
    }
}
