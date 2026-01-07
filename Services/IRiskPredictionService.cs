using Petrica_Alexandru_Lab5.Models;
using System.Threading.Tasks;

namespace Petrica_Alexandru_Lab5.Services
{
    public interface IRiskPredictionService
    {
        Task<string> PredictRiskAsync(RiskInput input);
    }
}
