namespace PetCare_App.Models
{
    public class VetContact
    {
        public int Id { get; set; } // Veteriner listesini veritabanı olarak yapmayı planlayıp daha sonra statik olmasına karar verdim, o yüzden Id alanı kullanılmıyor.
        public string Name { get; set; }    
        public string PhoneNumber { get; set; } 
        public string Address { get; set; }  
        public string City { get; set; }
        public string IconColor { get; set; } = "Teal";
    }
}
