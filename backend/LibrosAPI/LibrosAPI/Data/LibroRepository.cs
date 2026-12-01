using LibrosAPI.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace LibrosAPI.Data
{
    public class LibroRepository
    {
        private readonly IMongoCollection<Libro> _collection;

        public LibroRepository(IMongoClient client, IOptions<MongoSettings> options)
        {
            var settings = options.Value;
            _collection = client.GetDatabase(settings.Database).GetCollection<Libro>(settings.Collection);
        }


        public Task AsegurarIndiceAsync() =>
        
            _collection.Indexes.CreateOneAsync(new CreateIndexModel<Libro>(Builders<Libro>.IndexKeys.Ascending(x => x.Id), new CreateIndexOptions { Unique = true , Name = "UX_Libro_Id" }));

        public async Task<List<Libro>> ListarLibrosAsync(string? q)
        {
            var filter = Builders<Libro>.Filter.Empty;
            if (!string.IsNullOrEmpty(q))
            {
                var rx = new MongoDB.Bson.BsonRegularExpression(
                    System.Text.RegularExpressions.Regex.Escape(q.Trim()), "i");
                filter = Builders<Libro>.Filter.Or(
                    Builders<Libro>.Filter.Regex(x => x.Titulo, rx),
                    Builders<Libro>.Filter.Regex(x => x.Editorial, rx),
                    Builders<Libro>.Filter.Regex(x => x.Isbn, rx)
                );
            }
            return await _collection.Find(filter).SortBy(l => l.Titulo).ToListAsync();
        }

        public async Task<Libro?> ObtenerLibroAsync(Guid id) =>
            await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task<bool> ActualizarAsync(Guid currentId, Libro datos)
        {
            var update = Builders<Libro>.Update
                .Set(x => x.Titulo, datos.Titulo)
                .Set(x => x.Editorial, datos.Editorial)
                .Set(x => x.Isbn, datos.Isbn);
            var result = await _collection.UpdateOneAsync(x => x.Id == currentId, update);
            return result.ModifiedCount > 0;
        }

        public async Task<bool> EliminarAsync(Guid id)
        {
            var result = await _collection.DeleteOneAsync(x => x.Id == id);
            return result.DeletedCount > 0;
        }

        public async Task<bool> InsertarAsync(Libro libro)
        {
            try
            {
                await _collection.InsertOneAsync(libro);
                return true;
            }
            catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
            {
                return false;
            }
        }

        public static bool EsClaveDuplicada(Exception ex) =>
            ex is MongoWriteException writeEx && writeEx.WriteError.Category == ServerErrorCategory.DuplicateKey;
    }
}
