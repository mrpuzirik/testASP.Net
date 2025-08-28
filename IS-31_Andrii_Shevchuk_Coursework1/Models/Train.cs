namespace IS_31_Andrii_Shevchuk_Coursework1.Models
{
    public class Train
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsFavourite {  get; set; }
        public List <StationStop> Station { get; set; }
    }
}
