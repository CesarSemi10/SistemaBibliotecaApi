using Microsoft.Extensions.Caching.Memory;

namespace SistemaBiblioteca.Infrastructure.Cache
{
    public class CacheService
    {
        private readonly IMemoryCache _cache;

        public CacheService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public void Set(string key, object value)
        {
            _cache.Set(key, value, TimeSpan.FromMinutes(5));
        }

        public T? Get<T>(string key)
        {
            return _cache.Get<T>(key);
        }
    }
}
