using System.ComponentModel.DataAnnotations.Schema;

namespace BerberSaaS.Models
{
    public class Hizmet
    {
        public int Id { get; set; }
        public string HizmetAdi { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Fiyat { get; set; }

        public int BerberId { get; set; }
        public Berber Berber { get; set; }
    }
}