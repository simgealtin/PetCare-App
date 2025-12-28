using System;
using System.Collections.Generic; // Added for List
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using PetCare_App.Data;

namespace PetCare_App
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        public void LoadDashboardData()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    
                    TotalPetsText.Text = context.Pets.Count().ToString();

                    
                    var allVaccines = context.Vaccines.Include(v => v.Pet).ToList();

                    
                    List<AlertItem> alerts = new List<AlertItem>();

                    foreach (var v in allVaccines)
                    {
                        if (v.NextDueDate < DateTime.Today)
                        {
                            alerts.Add(new AlertItem
                            {
                                Id = v.Id,
                                
                                PetName = (v.Pet != null && !string.IsNullOrEmpty(v.Pet.Name)) ? v.Pet.Name : "Unknown Pet",
                                VaccineName = !string.IsNullOrEmpty(v.Name) ? v.Name : "Unnamed Vaccine",
                                DueDate = v.NextDueDate
                            });
                        }
                    }

                    
                    AlertsText.Text = alerts.Count.ToString();
                    OverdueList.ItemsSource = alerts;

                    NoAlertsText.Visibility = (alerts.Count == 0) ? Visibility.Visible : Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void MarkVaccineDone_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button btn && btn.Tag is int vaccineId)
                {
                    using (var context = new AppDbContext())
                    {
                        var vaccine = context.Vaccines.FirstOrDefault(v => v.Id == vaccineId);
                        if (vaccine != null)
                        {
                            vaccine.DateGiven = DateTime.Today;
                            vaccine.NextDueDate = DateTime.Today.AddYears(1);
                            context.SaveChanges();
                        }
                    }
                    LoadDashboardData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update Error: {ex.Message}");
            }
        }
    }

    
    public class AlertItem
    {
        public int Id { get; set; }
        public string PetName { get; set; }
        public string VaccineName { get; set; }
        public DateTime DueDate { get; set; }
    }
}