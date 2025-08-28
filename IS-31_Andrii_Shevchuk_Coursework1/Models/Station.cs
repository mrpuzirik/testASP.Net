namespace IS_31_Andrii_Shevchuk_Coursework1.Models
{
    public class Station
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Train> Train { get; set; }
    }
}
