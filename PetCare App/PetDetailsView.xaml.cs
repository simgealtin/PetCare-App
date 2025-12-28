using Microsoft.EntityFrameworkCore;
using PetCare_App.Data;
using PetCare_App.Models;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PetCare_App
{
    public partial class PetDetailsView : UserControl
    {
        private int _currentPetId;
        public PetDetailsView(int petId)
        {
            InitializeComponent();
            _currentPetId = petId;
            LoadPetData();

            var mainWindow = Application.Current.MainWindow;
            if (mainWindow != null && mainWindow.Background is System.Windows.Media.SolidColorBrush brush)
            {
                //ana pencerede arkaplanın karanlık mod mu diye kontrol edip ona göre pencerenin de karanlık mod olmasını sağlar.
                if (brush.Color.R == 48 && brush.Color.G == 48 && brush.Color.B == 48) 
                {
                    this.Background = (System.Windows.Media.SolidColorBrush)new System.Windows.Media.BrushConverter().ConvertFrom("#303030");
                }
            }
        }

        private void LoadPetData()
        {
            using (var context = new AppDbContext())
            {
                
                var pet = context.Pets
                                 .Include(p => p.Vaccines)
                                 .Include(p => p.Foods)
                                 .FirstOrDefault(p => p.Id == _currentPetId);
                                 

                if (pet != null)
                {
                    
                    PetNameText.Text = pet.Name;
                    PetBreedText.Text = pet.Species + " " + pet.Breed;

                    
                    int age = System.DateTime.Now.Year - pet.Birthday.Year;
                    PetAgeText.Text = age + " Years Old";

                    
                    VaccineGrid.ItemsSource = pet.Vaccines.ToList();

                    FoodGrid.ItemsSource = pet.Foods.ToList();
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.ActiveItem.Content = new PetsView();
        }

        private void AddFood_Click(object sender, RoutedEventArgs e)
        {
            AddFoodWindow foodWindow = new AddFoodWindow(_currentPetId);
            foodWindow.ShowDialog();

            
            LoadPetData();
        }

        private void AddVaccine_Click(object sender, RoutedEventArgs e)
        {
            
            AddVaccineWindow vacWindow = new AddVaccineWindow(_currentPetId);
            vacWindow.ShowDialog();

            
            LoadPetData();
        }
    }
}