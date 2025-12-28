using System.Collections.Generic;
using PetCare_App.Models;

namespace PetCare_App.Data
{
    public static class VetDirectoryData
    {
        public static List<VetContact> GetVets()
        {
            return new List<VetContact>
            {
                // -- Istanbul --
                new VetContact { Name = "Vetart Veteriner Polikliniği", City = "Istanbul", PhoneNumber = "(0216) 553 01 12", Address = "Cumhuriyet Cd. No:57", IconColor = "Blue" },
                new VetContact { Name = "Gizli Bahçe Veteriner Kliniği", City = "Istanbul", PhoneNumber = "(0216) 545 89 55", Address = "Mehmet Akfan Sokağı 63 A", IconColor = "Blue" },
                
                // -- Ankara --
                new VetContact { Name = "Dost Pati Veteriner Tıp Merkezi", City = "Ankara", PhoneNumber = "0532 650 49 23", Address = "Aşkabat Cd. no:70", IconColor = "Red" },
                new VetContact { Name = "Prestige Veteriner Tıp Merkezi", City = "Ankara", PhoneNumber = "0530 449 92 29", Address = "Bişkek Cd. 47/A", IconColor = "Red" },

                // -- Izmir --
                new VetContact { Name = "Alfa Veteriner Kliniği", City = "Izmir", PhoneNumber = "0551 598 48 38", Address = "1434. Sk. No:6", IconColor = "Purple" },
                new VetContact { Name = "Helen Veteriner Kliniği", City = "Izmir", PhoneNumber = "0544 435 36 02", Address = "364/8. Sk. No:2", IconColor = "Purple" },

                // -- Adana --
                new VetContact { Name = "Metropati Veteriner Kliniği", City = "Adana", PhoneNumber = "0533 714 78 85", Address = "Alparslan Türkeş Blv. 309/D", IconColor = "Orange" },
                new VetContact { Name = "Deva Veteriner Tıp Merkezi", City = "Adana", PhoneNumber = "(0322) 239 20 60", Address = "Şair hasibehatun Cd", IconColor = "Orange" },
                
                // -- Mersin --
                new VetContact { Name = "Mersin Veteriner Kliniği", City = "Mersin", PhoneNumber = "0543 418 01 33", Address = "33195. Sk. no:4", IconColor = "Green" },
            };
        }
    }
}
