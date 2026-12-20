using System.Threading.Tasks;

namespace Lojistik.Interface
{
    public interface IGeminiService
    {
        /// <summary>
        /// Gemini AI kullanarak rota analizi yapar.
        /// </summary>
        /// <param name="routeData">Analiz edilecek rota verisi (JSON veya metin)</param>
        /// <param name="analysisResult">Analiz sonucu (out parametresi)</param>
        /// <returns>Hata varsa hata mesajı, yoksa null/empty döner.</returns>
        string AnalyzeRoute(string routeData, out string analysisResult);
    }
}
