namespace CountryModel
{
    public class Country
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Capital { get; set; }
        public long Population { get; set; }
        public double Area { get; set; }
        public required string Continent { get; set; }
    }
}