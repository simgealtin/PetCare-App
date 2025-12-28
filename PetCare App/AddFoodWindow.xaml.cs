using System.Windows;
using PetCare_App.Data;
using PetCare_App.Models;

namespace PetCare_App
{
    public partial class AddFoodWindow : Window
    {
        private int _petId;

        public AddFoodWindow(int petId)
        {
            InitializeComponent();
            _petId = petId;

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

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(BrandBox.Text))
            {
                MessageBox.Show("Please enter a Brand.");
                return;
            }

            using (var context = new AppDbContext())
            {
                var newFood = new Food()
                {
                    Brand = BrandBox.Text,
                    Type = TypeBox.Text,
                    DailyAmount = AmountBox.Text,
                    PetId = _petId
                };

                context.Foods.Add(newFood);
                context.SaveChanges();
            }

            this.Close();
        }
    }
}