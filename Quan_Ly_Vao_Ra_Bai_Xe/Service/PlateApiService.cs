using System.Net.Http.Headers;
using System.Text.Json;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Service
{
    public static class PlateApiService
    {
        private const string ApiUrl = "http://localhost:8000/read_plate";
        private const string ApiKey = "changeme";

        public static async Task<(string plate, byte[] cropBytes)> CallApi(string filePath)
        {
            using var client = new HttpClient();
            using var form = new MultipartFormDataContent();

            var fileBytes = File.ReadAllBytes(filePath);
            var fileContent = new ByteArrayContent(fileBytes);
            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/jpeg");
            form.Add(fileContent, "file", Path.GetFileName(filePath));

            form.Add(new StringContent(ApiKey), "x_api_key");
            form.Add(new StringContent("true"), "return_crop");

            var response = await client.PostAsync(ApiUrl, form);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(result);
            var root = doc.RootElement;

            if (root.TryGetProperty("plates", out var platesElem) && platesElem.GetArrayLength() > 0)
            {
                var first = platesElem[0];
                string plate = first.GetProperty("text").GetString();
                byte[] cropBytes = null;

                if (first.TryGetProperty("crop_base64", out var cropElem))
                {
                    cropBytes = Convert.FromBase64String(cropElem.GetString());
                }

                return (plate, cropBytes);
            }

            return (null, null);
        }
    }
}
