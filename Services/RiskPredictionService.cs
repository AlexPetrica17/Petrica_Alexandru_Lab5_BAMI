using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Petrica_Alexandru_Lab5.Models;
using Petrica_Alexandru_Lab5.Services;

namespace Nume_Prenume_Lab5.Services
{
    public class RiskPredictionService : IRiskPredictionService
    {
        private readonly HttpClient _httpClient;

        public RiskPredictionService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> PredictRiskAsync(RiskInput input)
        {
            var response = await _httpClient.PostAsJsonAsync("/predict", input);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<RiskApiResponse>();
            return result?.predictedLabel;
        }

        private class RiskApiResponse
        {
            public string predictedLabel { get; set; }
        }
    }
}