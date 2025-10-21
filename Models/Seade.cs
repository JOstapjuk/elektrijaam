namespace elektrijaam.Models
{
    public class Seade
    {
        public int Id { get; set; }
        public string Nimetus { get; set; }
        public string Tootja { get; set; }
        public DateTime JargmineHooldusaeg { get; set; }
        public decimal Jaakmaksumus { get; set; }
        public decimal Soetusmaksumus { get; set; }
        public bool Aktiivne { get; set; }
    }
}
