namespace nigers.Model
{
    public class Car
    {
        public int Id { get; set; }
        public required  string Modeles { get; set; }
        public required  string Company { get; set; }
        public required  int Hp { get; set; }
        public required int Year { get; set; }
        public required string Description { get; set; }
        public required string PhotoSrc { get; set; }
    }
}
