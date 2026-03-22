namespace TallerPractico3_DogAPI.Models
{
    public class Breed
    {
        public string id { get; set; }
        public string type { get; set; }
        public BreedAttributes attributes { get; set; }
    }

    public class BreedAttributes
    {
        public string name { get; set; }
        public string description { get; set; }

        public Range life { get; set; }
        public Range male_weight { get; set; }
        public Range female_weight { get; set; }

        public bool hypoallergenic { get; set; }
    }

    public class Range
    {
        public int min { get; set; }
        public int max { get; set; }
    }

    public class DogApiResponse
    {
        public List<Breed> data { get; set; }
    }
}