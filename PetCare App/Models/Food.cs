using System;

namespace PetCare_App.Models
{
    public class Food
    {
        public int Id { get; set; }

        public string Brand { get; set; } = string.Empty; 
        public string Type { get; set; } = string.Empty; 
        public string DailyAmount { get; set; } = string.Empty; 

        // belli bir evcil hayvana bağlı yapmak için
        public int PetId { get; set; }
        public virtual Pet? Pet { get; set; }
    }
}