using System;
using System.Collections.Generic;

namespace PetCare_App.Models
{
    public class Pet
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public string Breed { get; set; } = string.Empty;
        public DateTime Birthday { get; set; }
        public string ImagePath { get; set; } = string.Empty;

        public virtual List<Vaccine> Vaccines { get; set; } = new List<Vaccine>();
        public virtual ICollection<Food> Foods { get; set; } = new List<Food>();
    }
}