namespace PeliculasApi.Services
{
    public interface ISaveFiles
    {
        //This is to save in azure so we are not going to use it here
        Task<string> Save(string container, IFormFile file);
        Task Delete(string? route, string container);
        async Task<string> Edit(string? route, string container, IFormFile file)
        {
            await Delete(route, container);
            return await Save(container, file);
        }
    }
}
