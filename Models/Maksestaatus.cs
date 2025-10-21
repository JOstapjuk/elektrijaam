namespace elektrijaam.Models
{
    public class Maksestaatus
    {
        public int Id { get; set; }
        public bool Makseseisund { get; set; }
        public DateTime MaksmiseTahtaeg { get; set; }
        public decimal MakstudSumma { get; set; }
        public DateTime? MaksmiseKuupaev { get; set; }
    }
}
