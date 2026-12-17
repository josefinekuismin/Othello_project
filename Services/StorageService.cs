using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;

namespace Othello.Services
{
    public class StorageService
    {
        private readonly HttpClient _httpClient;
        private readonly string _supabaseUrl;
        private readonly string _secretKey;
        private readonly string _bucket;

        public StorageService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;

            _supabaseUrl = configuration["Supabase:Url"]
                ?? throw new InvalidOperationException(
                    "Supabase URL saknas.");

            _secretKey = configuration["Supabase:SecretKey"]
                ?? throw new InvalidOperationException(
                    "Supabase API-nyckel saknas.");

            _bucket = configuration["Supabase:Bucket"]
                ?? throw new InvalidOperationException(
                    "Supabase bucket saknas.");

            _supabaseUrl = _supabaseUrl.TrimEnd('/');
        }

        public async Task<string> UploadProfilePictureAsync(
            IFormFile file)
        {
            // Skapar ett unikt filnamn
            var extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            var fileName = $"{Guid.NewGuid()}{extension}";

            // Adressen för uppladdning
            var uploadUrl =
                $"{_supabaseUrl}/storage/v1/object/{_bucket}/{fileName}";

            // Läser bildfilen
            using var stream = file.OpenReadStream();
            using var content = new StreamContent(stream);

            content.Headers.ContentType =
                new MediaTypeHeaderValue(file.ContentType);

            // Skapar HTTP-anropet
            using var request = new HttpRequestMessage(
                HttpMethod.Post, uploadUrl);

            request.Headers.Add("apikey", _secretKey);

            // Stöd för äldre service_role-nycklar
            if (!_secretKey.StartsWith("sb_secret_"))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer", _secretKey);
            }

            request.Content = content;

            // Skickar bilden till Supabase
            using var response =
                await _httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            // Returnerar bildens publika URL
            return $"{_supabaseUrl}/storage/v1/object/public/{_bucket}/{fileName}";
        }
        public async Task DeleteProfilePictureAsync(string? imageUrl)
        {
            // Ingen egen profilbild finns
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return;
            }

            // Kontrollerar att bilden tillhör vår bucket
            var publicUrl =
                $"{_supabaseUrl}/storage/v1/object/public/{_bucket}/";

            if (!imageUrl.StartsWith(publicUrl, StringComparison.Ordinal))
            {
                return;
            }

            // Hämtar filnamnet från bildens URL
            var fileName = imageUrl.Substring(publicUrl.Length);

            // Kontrollerar att det är ett filnamn som vi har skapat
            if (!Guid.TryParseExact(
                Path.GetFileNameWithoutExtension(fileName),
                "D",
                out _) ||
                fileName.Contains('/') ||
                fileName.Contains('\\'))
            {
                return;
            }

            // Adressen för borttagning
            var deleteUrl =
                $"{_supabaseUrl}/storage/v1/object/{_bucket}/{Uri.EscapeDataString(fileName)}";

            using var request = new HttpRequestMessage(
                HttpMethod.Delete, deleteUrl);

            request.Headers.Add("apikey", _secretKey);

            // Stöd för äldre service_role-nycklar
            if (!_secretKey.StartsWith("sb_secret_"))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer", _secretKey);
            }

            using var response =
                await _httpClient.SendAsync(request);

            // Bilden är redan borttagen
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return;
            }

            response.EnsureSuccessStatusCode();
        }
    }
}