using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 

namespace PetCare_App.Models
{
    public class Vaccine
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime DateGiven { get; set; }
        public DateTime NextDueDate { get; set; }
        public int PetId { get; set; }
        public virtual Pet? Pet { get; set; }

      
        [NotMapped]
        public string StatusColor
        {
            get
            {
                if (DateTime.Now > NextDueDate)
                {
                    return "Red"; 
                }
                return "Black"; 
            }
        }
    }
}