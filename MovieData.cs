namespace MovieAdvisorApp
{
    public class MovieData
    {
        // Redoslijed je bitan za JSON serijalizaciju
        public int id { get; set; } = 1;
        public string title { get; set; }
        public double vote_average { get; set; } = 0.0;
        public int vote_count { get; set; } = 100;
        public string status { get; set; } = "Released";
        public string release_date { get; set; } = "2026-01-01";
        public int revenue { get; set; } = 0;
        public int runtime { get; set; }
        public string adult { get; set; } = "False";
        public string backdrop_path { get; set; } = "";
        public int budget { get; set; }
        public string homepage { get; set; } = "";
        public string imdb_id { get; set; } = "";
        public string original_language { get; set; } = "en";
        public string original_title { get; set; } = "";
        public string overview { get; set; } = "";
        public double popularity { get; set; } = 0.0;
        public string poster_path { get; set; } = "";
        public string tagline { get; set; } = "";
        public string genres { get; set; }
        public string production_companies { get; set; } = "";
        public string production_countries { get; set; } = "";
        public string spoken_languages { get; set; } = "";
        public string keywords { get; set; } = "";
    }
}
