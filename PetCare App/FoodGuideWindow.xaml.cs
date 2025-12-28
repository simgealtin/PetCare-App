using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using PetCare_App.Models;

namespace PetCare_App
{
    public partial class FoodGuideWindow : Window
    {
        public FoodGuideWindow()
        {
            InitializeComponent();
            LoadFoodFacts();
        }

        private void LoadFoodFacts()
        {
            
            List<FoodFact> facts = new List<FoodFact>
            {
                // --- HARMFUL ---
                new FoodFact { Name = "Chocolate", IsHarmful = true, Description = "EXTREMELY TOXIC. Contains theobromine which can stop a dog's heart. Keep away at all costs." },
                new FoodFact { Name = "Grapes & Raisins", IsHarmful = true, Description = "Can cause sudden kidney failure in dogs. Even a small amount can be fatal." },
                new FoodFact { Name = "Onions & Garlic", IsHarmful = true, Description = "Damages red blood cells and causes anemia. Powdered forms are even more potent." },
                new FoodFact { Name = "Cooked Bones", IsHarmful = true, Description = "Can splinter easily and puncture the stomach or intestines. Only give raw bones." },
                new FoodFact { Name = "Xylitol (Gum)", IsHarmful = true, Description = "Found in sugar-free gum and peanut butter. Causes rapid insulin release and liver failure." },

                // --- SAFE ---
                new FoodFact { Name = "Carrots", IsHarmful = false, Description = "Excellent low-calorie snack. Good for teeth and rich in Vitamin A." },
                new FoodFact { Name = "Plain Rice", IsHarmful = false, Description = "Great for upset stomachs. Easy to digest and provides energy." },
                new FoodFact { Name = "Pumpkin", IsHarmful = false, Description = "Pure canned pumpkin (not pie mix) is great for digestion and helps with diarrhea." },
                new FoodFact { Name = "Peanut Butter", IsHarmful = false, Description = "High in protein and healthy fats. Make sure it DOES NOT contain Xylitol." },
                new FoodFact { Name = "Apples", IsHarmful = false, Description = "Good source of fiber and vitamins. REMOVE seeds and core before feeding." }
            };

            FoodList.ItemsSource = facts;
        }

        private void Item_Click(object sender, RoutedEventArgs e)
        {
            
            Button btn = (Button)sender;
            FoodFact fact = (FoodFact)btn.Tag;

            
            string title = fact.IsHarmful ? "⚠️ WARNING" : "✅ GOOD SNACK";
            MessageBoxImage icon = fact.IsHarmful ? MessageBoxImage.Warning : MessageBoxImage.Information;

            MessageBox.Show(fact.Description, $"{title}: {fact.Name}", MessageBoxButton.OK, icon);
        }
    }
}