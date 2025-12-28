using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using PetCare_App.Data;   
using PetCare_App.Models; 
namespace PetCare_App
{
    public partial class ContactsView : UserControl
    {
        
        private List<VetContact> _allContacts;

        public ContactsView()
        {
            InitializeComponent();

            
            _allContacts = VetDirectoryData.GetVets();

            
            ContactsList.ItemsSource = _allContacts;
        }

        
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string query = SearchBox.Text.ToLower();

            
            var filteredList = _allContacts.Where(v => v.City.ToLower().Contains(query)).ToList();

            
            ContactsList.ItemsSource = filteredList;
        }
    }
}