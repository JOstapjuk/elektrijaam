using System.Text.Json.Serialization;

namespace elektrijaam.Models
{
    public class Tarbija
    {
        public int Id { get; set; }
        public string Nimi { get; set; }

        public int KontaktandmedId { get; set; }
        public Kontaktandmed Kontaktandmed { get; set; }

        public int AsukohtId { get; set; }
        public Asukoht Asukoht { get; set; }

        [JsonIgnore]
        public List<Arve> Arved { get; set; }
    }

}
