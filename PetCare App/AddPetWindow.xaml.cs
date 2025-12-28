using System;
using System.Windows;
using PetCare_App.Data;
using PetCare_App.Models;

namespace PetCare_App
{
    public partial class AddPetWindow : Window
    {
        public AddPetWindow()
        {
            InitializeComponent();
            BirthdayPicker.SelectedDate = DateTime.Today;

            //ana pencerede arkaplanın karanlık mod mu diye kontrol edip ona göre pencerenin de karanlık mod olmasını sağlar.
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow != null && mainWindow.Background is System.Windows.Media.SolidColorBrush brush)
            {
                
                if (brush.Color.R == 48 && brush.Color.G == 48 && brush.Color.B == 48) 
                {
                    this.Background = (System.Windows.Media.SolidColorBrush)new System.Windows.Media.BrushConverter().ConvertFrom("#303030");
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
           
            if (string.IsNullOrWhiteSpace(NameBox.Text) || string.IsNullOrWhiteSpace(SpeciesBox.Text))
            {
                MessageBox.Show("Please enter at least a Name and Species.");
                return;
            }

            
            using (var context = new AppDbContext())
            {
                var newPet = new Pet()
                {
                    Name = NameBox.Text,
                    Species = SpeciesBox.Text,
                    Breed = BreedBox.Text,
                    Birthday = BirthdayPicker.SelectedDate ?? DateTime.Today
                };

                context.Pets.Add(newPet);
                context.SaveChanges();
            }

            
            this.Close();
        }
    }
}