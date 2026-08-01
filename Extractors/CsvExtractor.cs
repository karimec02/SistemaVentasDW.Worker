using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SistemaVentasDW.Worker.Interfaces;
using SistemaVentasDW.Worker.Services;

namespace SistemaVentasDW.Worker.Extractors
{
    public class CsvExtractor : IExtractor
    {
        private readonly ILogger<CsvExtractor> _logger;
        private readonly ETLService _etlService;

        public CsvExtractor(
            ILogger<CsvExtractor> logger,
            ETLService etlService)
        {
            _logger = logger;
            _etlService = etlService;
        }

        public async Task ExtraerAsync()
        {
            _logger.LogInformation("Iniciando extracción desde archivos CSV...");

            await _etlService.EjecutarETLAsync();

            _logger.LogInformation("Extracción CSV finalizada.");
        }
    }
}