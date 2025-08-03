using System.ComponentModel.DataAnnotations;

namespace efcoreApp.Data
{
    public class Ogrenci
    {
        // id => primary key
        [Key]   // db tarafında primary key olması için eklendi
        public int OgrenciId { get; set; }

        public string? OgrenciAd { get; set; }
        public string? OgrenciSoyad { get; set; }
        public string? AdSoyad { get { return this.OgrenciAd + " " + this.OgrenciSoyad; } }
        public string? Email { get; set; }
        public string? Telefon { get; set; }

        public ICollection<KursKayit> KursKayitlari { get; set; } = new List<KursKayit>();
    }
}