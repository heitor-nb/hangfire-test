using System;
using Hangfire;

namespace HangfireTest;

public class HangfireBootstrapService : IHostedService
{
    private const string JobId = "test-job";
    private const int MaxTentativas = 5;
    private static readonly TimeSpan IntervaloEntreTentativas = TimeSpan.FromSeconds(30);

    private readonly IRecurringJobManager _recurringJobManager;
    private readonly ILogger<HangfireBootstrapService> _logger;

    public HangfireBootstrapService(
        IRecurringJobManager recurringJobManager,
        ILogger<HangfireBootstrapService> logger)
    {
        _recurringJobManager = recurringJobManager;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        for (var tentativa = 1; tentativa <= MaxTentativas; tentativa++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                _logger.LogInformation(
                    "Registrando recurring job do Hangfire. Tentativa {Tentativa}/{MaxTentativas}.",
                    tentativa,
                    MaxTentativas);

                _recurringJobManager.AddOrUpdate<TestJob>(
                    JobId,
                    job => job.Execute(),
                    Cron.Minutely());

                _logger.LogInformation(
                    "Recurring job {JobId} registrado com sucesso.",
                    JobId);

                return;
            }
            catch (Exception ex) when (tentativa < MaxTentativas)
            {
                _logger.LogWarning(
                    ex,
                    "Falha ao registrar recurring job do Hangfire. Nova tentativa em {DelaySeconds}s.",
                    IntervaloEntreTentativas.TotalSeconds);

                await Task.Delay(IntervaloEntreTentativas, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Nao foi possivel registrar recurring job do Hangfire apos {MaxTentativas} tentativas.",
                    MaxTentativas);

                throw;
            }
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}

