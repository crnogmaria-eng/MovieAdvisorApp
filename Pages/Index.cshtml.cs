using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace MovieAdvisorApp.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty] public string SelectedGenre { get; set; }
        [BindProperty] public int SelectedBudget { get; set; }
        public string PredictionResult { get; set; }
        public string ScoreValue { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            // PROŠIRENA LISTA: Svaki film nosi svoje stvarne karakteristike
            var kandidati = new List<MovieCandidate> {
                new MovieCandidate { Title = "Inception", Budget = 160000000, Runtime = 148, Genre = "Science Fiction" },
                new MovieCandidate { Title = "The Godfather", Budget = 6000000, Runtime = 175, Genre = "Drama" },
                new MovieCandidate { Title = "The Exorcist", Budget = 12000000, Runtime = 122, Genre = "Horror" },
                new MovieCandidate { Title = "The Hangover", Budget = 35000000, Runtime = 100, Genre = "Comedy" },
                new MovieCandidate { Title = "Toy Story", Budget = 30000000, Runtime = 81, Genre = "Animation" },
                new MovieCandidate { Title = "Gladiator", Budget = 103000000, Runtime = 155, Genre = "Action" },
                new MovieCandidate { Title = "The Shining", Budget = 19000000, Runtime = 146, Genre = "Horror" },
                new MovieCandidate { Title = "Superbad", Budget = 20000000, Runtime = 113, Genre = "Comedy" }
            };

            double najboljaOcjena = -1;
            string najboljiFilm = "";

            // Handler za zaobilaženje problema s SSL certifikatima na localhostu
            var handler = new HttpClientHandler()
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };

            using (var client = new HttpClient(handler))
            {
                // TVOJ API KLJUČ
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "14nsFNcXWI1jTVtSbjm9jLSOdpBiBkjc");

                foreach (var k in kandidati)
                {
                    // AKO KORISNIK ODABERE ŽANR, TESTIRAMO SAMO FILMOVE TOG ŽANRA 
                    // ILI MOŽEŠ OSTAVITI DA TESTIRA SVE, PA ŠTO MODEL KAŽE
                    var movie = new MovieData
                    {
                        title = k.Title,
                        genres = k.Genre, // Šaljemo stvarni žanr filma
                        budget = k.Budget,
                        runtime = k.Runtime,
                        original_title = k.Title
                    };

                    // JSON formatiranje - VAŽNO: Koristimo ContractResolver za veliko "I" u Inputs
                    var settings = new JsonSerializerSettings
                    {
                        ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver()
                    };

                    var requestWrapper = new
                    {
                        Inputs = new { input1 = new List<MovieData> { movie } },
                        GlobalParameters = new Dictionary<string, string>()
                    };

                    string jsonPayload = JsonConvert.SerializeObject(requestWrapper, settings);
                    var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                    // TVOJ ENDPOINT URL
                    var response = await client.PostAsync("http://3aa4b0c4-7489-416b-becb-cbe91765b3a7.polandcentral.azurecontainer.io/score", content);

                    if (response.IsSuccessStatusCode)
                    {
                        var jsonString = await response.Content.ReadAsStringAsync();
                        dynamic jsonResponse = JsonConvert.DeserializeObject(jsonString);

                        // Izvlačenje predviđene ocjene iz Azure odgovora
                        double trenutnaOcjena = jsonResponse.Results.WebServiceOutput0[0]["Scored Labels"];

                        // Ako je korisnik odabrao specifičan žanr, dajemo mu mali bonus u rangiranju
                        // (Ovo pomaže da aplikacija više "poštuje" tvoj odabir)
                        double konacniRanking = trenutnaOcjena;
                        if (k.Genre.Equals(SelectedGenre, StringComparison.OrdinalIgnoreCase))
                        {
                            konacniRanking += 1.0; // Bonus za podudaranje žanra
                        }

                        if (konacniRanking > najboljaOcjena)
                        {
                            najboljaOcjena = konacniRanking;
                            // Za prikaz na ekranu koristimo stvarnu ocjenu bez bonusa
                            ScoreValue = trenutnaOcjena.ToString("0.0");
                            najboljiFilm = k.Title;
                        }
                    }
                }
            }

            PredictionResult = najboljiFilm;
            return Page();
        }
    }

    // Pomoćna klasa za listu kandidata
    public class MovieCandidate
    {
        public string Title { get; set; }
        public int Budget { get; set; }
        public int Runtime { get; set; }
        public string Genre { get; set; }
    }
}