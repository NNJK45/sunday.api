namespace SUNDAY.TOOLS.FileConverter
{
    public static class ImageUrlToBase64
    {
        private static readonly HttpClient httpClient = new HttpClient();

        public static async Task<string> ConvertImage(string imageUrl)
        {
            // Télécharge l'image
            var response = await httpClient.GetAsync(imageUrl);
            response.EnsureSuccessStatusCode();

            // Lit les bytes
            byte[] imageBytes = await response.Content.ReadAsByteArrayAsync();

            // Récupère le MIME type depuis la réponse HTTP
            string mimeType = response.Content.Headers.ContentType?.MediaType ?? "image/jpeg";

            // Convertit en base64
            string base64String = Convert.ToBase64String(imageBytes);
            return $"data:{mimeType};base64,{base64String}";

        }

    }
}
