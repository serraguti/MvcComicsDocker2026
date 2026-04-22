using Microsoft.EntityFrameworkCore;
using MvcComicsDocker.Comics;
using MvcComicsDocker.Models;

namespace MvcComicsDocker.Repositories
{
    public class RepositoryComics
    {
        private ComicsContext context;

        public RepositoryComics(ComicsContext context)
        {
            this.context = context;
        }

        public async Task<List<Comic>> GetComicsAsync()
        {
            return await this.context.Comics.ToListAsync();
        }

        private async Task<int> GetMaxIdComicAsync()
        {
            return await this.context.Comics
                .MaxAsync(z => z.IdComic) + 1;
        }

        public async Task CreateComicAsync(string titulo, string imagen)
        {
            Comic c = new Comic();
            c.IdComic = await this.GetMaxIdComicAsync();
            c.Nombre = titulo;
            c.Imagen = imagen;
            await this.context.Comics.AddAsync(c);
            await this.context.SaveChangesAsync();
        }
    }
}
