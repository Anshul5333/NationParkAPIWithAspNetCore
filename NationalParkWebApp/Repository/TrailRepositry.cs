using NationalParkWebApp.Models;
using NationalParkWebApp.Repository.IRepository;

namespace NationalParkWebApp.Repository
{
    public class TrailRepositry:Repository<Trail>,ITrailRepository
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public TrailRepositry(IHttpClientFactory httpClientFactory):base(httpClientFactory)
        {
            
        }
    }
}
