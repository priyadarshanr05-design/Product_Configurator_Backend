using Microsoft.Extensions.Options;
using Product_Configurator_Backend.Models;

namespace Product_Configurator_Backend.Services
{
    public class BackendService
    {
        private readonly BackendOptions _options;

        public BackendService(IOptions<BackendOptions> options)
        {
            _options = options.Value;
        }

        public void PrintBackendUrl()
        {
            Console.WriteLine($"Backend URL: {_options.BackendHost}");
        }
    }
}
