using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCare_App.Models
{
    public class FoodFact
    {
        public string Name { get; set; }        
        public string Description { get; set; } 
        public bool IsHarmful { get; set; }     

     
        public string IconKind => IsHarmful ? "Skull" : "CheckCircle";
        public string Color => IsHarmful ? "Red" : "Green";
    }
}
