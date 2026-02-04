using carbon_index.Data;
using carbon_index.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace carbon_index.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IHttpClientFactory _http;

        public IndexModel(AppDbContext context, IHttpClientFactory http)
        {
            _context = context;
            _http = http;
        }

        [BindProperty]
        public DateTime LookupDate { get; set; }

        public string Intensity { get; set; }

        public int IntensityValue { get; set; }

        public List<CarbonIndex> History { get; set; }
        public async Task OnGetAsync()
        {
            History = await _context.CarbonIndexes.ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {

            var client = _http.CreateClient();

            string date = LookupDate.ToString("yyyy-MM-dd");
            string url = String.Format("https://api.carbonintensity.org.uk/intensity/{0}", date);

            var response = await client.GetStringAsync(url);
            var data = JsonSerializer.Deserialize<JsonElement>(response).GetProperty("data");

            if (data.EnumerateArray().Count() > 0)
            {
                var intensity = data.EnumerateArray().FirstOrDefault().GetProperty("intensity");

                Intensity = intensity.GetProperty("index").ToString();

                switch (Intensity)
                {
                    case "very low":
                        IntensityValue = 10;
                        break;
                    case "low":
                        IntensityValue = 25;
                        break;
                    case "moderate":
                        IntensityValue = 50;
                        break;
                    case "high":
                        IntensityValue = 75;
                        break;
                    case "very high":
                        IntensityValue = 100;
                        break;
                    default:
                        IntensityValue = 0;
                        break;
                }

                _context.CarbonIndexes.Add(new CarbonIndex
                {
                    LookUp = LookupDate,
                    Intensity = Intensity,
                    IntensityValue = IntensityValue,
                    CreatedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
            }

            History = await _context.CarbonIndexes.ToListAsync();

            return Page();
        }
    }
}
