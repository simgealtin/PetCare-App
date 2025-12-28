using System;
using System.Windows;
using PetCare_App.Data;
using PetCare_App.Models;

namespace PetCare_App
{
    public partial class AddVaccineWindow : Window
    {
        private int _petId; 

        public AddVaccineWindow(int petId)
        {
            InitializeComponent();
            _petId = petId;
            DateGivenPicker.SelectedDate = DateTime.Today;

            var mainWindow = Application.Current.MainWindow;
            if (mainWindow != null && mainWindow.Background is System.Windows.Media.SolidColorBrush brush)
            {
                // ana pencerede arkaplanın karanlık mod mu diye kontrol edip ona göre pencerenin de karanlık mod olmasını sağlar.
                if (brush.Color.R == 48 && brush.Color.G == 48 && brush.Color.B == 48) 
                {
                    this.Background = (System.Windows.Media.SolidColorBrush)new System.Windows.Media.BrushConverter().ConvertFrom("#303030");
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(VaccineNameCombo.Text))
            {
                MessageBox.Show("Please select or type a vaccine name.");
                return;
            }

            
            DateTime dateGiven = DateGivenPicker.SelectedDate.Value;
            DateTime nextDue = dateGiven.AddYears(1); 

            if (DurationCombo.Text == "3 Years") nextDue = dateGiven.AddYears(3);
            if (DurationCombo.Text == "6 Months") nextDue = dateGiven.AddMonths(6);

            
            Vaccine newVac = new Vaccine()
            {
                Name = VaccineNameCombo.Text,
                DateGiven = dateGiven,
                NextDueDate = nextDue,
                PetId = _petId 
            };

            
            using (var context = new AppDbContext())
            {
                context.Vaccines.Add(newVac);
                context.SaveChanges();
            }

            this.Close();
        }
    }
}