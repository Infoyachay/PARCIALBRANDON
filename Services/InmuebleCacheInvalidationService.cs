using pc2brandon.Services;

namespace pc2brandon.Services
{
    public interface IInmuebleCacheInvalidationService
    {
        Task InvalidateInmuebleCache();
    }

    public class InmuebleCacheInvalidationService : IInmuebleCacheInvalidationService
    {
        private readonly ICacheService _cacheService;
        private readonly ILogger<InmuebleCacheInvalidationService> _logger;

        public InmuebleCacheInvalidationService(ICacheService cacheService, ILogger<InmuebleCacheInvalidationService> logger)
        {
            _cacheService = cacheService;
            _logger = logger;
        }

        public async Task InvalidateInmuebleCache()
        {
            try
            {
                // Invalidar cachés relacionados con catálogo
                await _cacheService.RemoveByPatternAsync("catalogo_*");
                _logger.LogInformation("Cache invalidated for inmuebles catalog");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error invalidating inmueble cache");
            }
        }
    }
}