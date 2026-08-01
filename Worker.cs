using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SistemaVentasDW.Worker.Services;

namespace SistemaVentasDW.Worker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> logger;
        private readonly ETLService etlService;

        public Worker(
            ILogger<Worker> logger,
            ETLService etlService)
        {
            this.logger = logger;
            this.etlService = etlService;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            try
            {
                logger.LogInformation(
                    "=================================");

                logger.LogInformation(
                    "     SISTEMA VENTAS DW WORKER");

                logger.LogInformation(
                    "=================================");

                await etlService.EjecutarETLAsync();

                logger.LogInformation(
                    "=================================");

                logger.LogInformation(
                    "          ETL FINALIZADO");

                logger.LogInformation(
                    "=================================");
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Error durante el proceso ETL");
            }
        }
    }
}