using System.ComponentModel.DataAnnotations;

namespace efcoreApp.Data
{
    public class KursKayit
    {
        [Key]
        public int KayitId { get; set; }
        public int OgrenciId { get; set; } //foreign key
        public int KursId { get; set; } //foreign key 

        public Ogrenci? Ogrenci { get; set; }

        public Kurs? Kurs { get; set; }

        // 1 nolu kayit => 5 id'li öğrenci, 8 no'lu kursa kayit oldu

        public DateTime KayitTarihi { get; set; }
    }
}