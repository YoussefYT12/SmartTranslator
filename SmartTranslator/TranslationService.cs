using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text;
using UglyToad.PdfPig;
using System.Threading.Tasks;

namespace SmartTranslator
{
    public class TranslationService
    {
        private readonly HttpClient _httpClient;

        private const string BaseUrl = Your_IP > "";

        public TranslationService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromMinutes(5); 
        }

        public async Task<string> TranslateAsync(string text)
        {
            try
            {
                var content = new MultipartFormDataContent();
                content.Add(new StringContent(text), "q");
                content.Add(new StringContent("en"), "source");
                content.Add(new StringContent("ar"), "target");
                content.Add(new StringContent("text"), "format");

                var response = await _httpClient.PostAsync(BaseUrl, content);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<TranslationResponse>(json);
                    return result.TranslatedText;
                }
                return $"Error: {response.StatusCode}";
            }
            catch (Exception ex)
            {
                return $"Exception: {ex.Message}";
            }
        }



        public async Task<string> ExtractTextFromPdf(string filePath)
        {
            var textBuilder = new StringBuilder();

            using (var pdf = PdfDocument.Open(filePath))
            {
                foreach (var page in pdf.GetPages())
                {
                    // استخراج الكلمات وترتيبها بشكل منطقي
                    var letters = page.Letters;
                    textBuilder.AppendLine(page.Text);
                }
            }
            return textBuilder.ToString();
        }


        public List<string> SplitTextIntoChunks(string text, int chunkSize = 2000)
        {
            var chunks = new List<string>();
            for (int i = 0; i < text.Length; i += chunkSize)
            {
                if (i + chunkSize > text.Length)
                    chunks.Add(text.Substring(i));
                else
                    chunks.Add(text.Substring(i, chunkSize));
            }
            return chunks;
        }

    }
}
