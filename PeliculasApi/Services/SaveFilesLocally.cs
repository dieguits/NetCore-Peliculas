
namespace PeliculasApi.Services
{
    public class SaveFilesLocally : ISaveFiles
    {
        private readonly IWebHostEnvironment env;
        private readonly IHttpContextAccessor httpContextAccessor;

        public SaveFilesLocally(IWebHostEnvironment env, 
            IHttpContextAccessor httpContextAccessor) {
            this.env = env;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> Save(string container, IFormFile file)
        {
            var extention = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{extention}";
            string folder = Path.Combine(env.WebRootPath, container);

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string route = Path.Combine(folder, fileName);
            using (var ms = new MemoryStream())
            {
                await file.CopyToAsync(ms);
                var content = ms.ToArray();
                await File.WriteAllBytesAsync(route, content);
            }

            var request = httpContextAccessor.HttpContext!.Request!;

            var url = $"{request.Scheme}://{request.Host}";
            var fileUrl = Path.Combine(url, container, fileName).Replace("\\", "/");

            return fileUrl;
        }

        public Task Delete(string? route, string container)
        {
            if (string.IsNullOrWhiteSpace(route))
            {
                return Task.CompletedTask;
            }

            var fileName = Path.GetFileName(route);
            var fileDirectory = Path.Combine(env.WebRootPath, container, fileName);

            if (File.Exists(fileDirectory))
            {
                File.Delete(fileDirectory);
            }

            return Task.CompletedTask;
        }
    }
}
