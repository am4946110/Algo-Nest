namespace AlgoNest.Models
{
    public class GeoLocationService
    {
        private readonly HttpClient _httpClient;

        public GeoLocationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GetCountryFromIpAsync(string ip)
        {
            try
            {
                var url = $"http://ip-api.com/json/{ip}?fields=country";
                var response = await _httpClient.GetFromJsonAsync<GeoResponse>(url);
                return response?.Country ?? "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }

        private class GeoResponse
        {
            public string Country { get; set; }
        } 
    }
}
