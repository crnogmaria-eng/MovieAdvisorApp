using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieAdvisorApp;
using Newtonsoft.Json;
using System.Net.Http.Headers;

public class IndexModel : PageModel
{
    [BindProperty]
    public string SelectedGenre { get; set; }
    [BindProperty]
    public int SelectedBudget { get; set; }

    public string PredictionResult { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        var movie = new MovieData
        {
            title = "Korisnički izbor",
            genres = SelectedGenre,
            budget = SelectedBudget,
            runtime = 120,
            original_title = "Korisnički izbor"
        };

        using (var client = new HttpClient())
        {
            var requestBody = new
            {
                Inputs = new Dictionary<string, List<MovieData>> { { "input1", new List<MovieData> { movie } } },
                GlobalParameters = new Dictionary<string, string>()
            };

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "14nsFNcXWI1jTVtSbjm9jLSOdpBiBkjc");
            var response = await client.PostAsJsonAsync("http://3aa4b0c4-7489-416b-becb-cbe91765b3a7.polandcentral.azurecontainer.io/score", requestBody);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                dynamic jsonResponse = JsonConvert.DeserializeObject(result);
                // Izvlačenje ocjene iz odgovora
                double score = jsonResponse.Results.WebServiceOutput0[0]["Scored Labels"];
                PredictionResult = score.ToString("0.00");
            }
        }
        return Page();
    }
}
