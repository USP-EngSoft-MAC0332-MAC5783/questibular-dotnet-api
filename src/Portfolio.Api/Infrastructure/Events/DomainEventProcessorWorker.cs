namespace Portfolio.Api.Infrastructure.Events;

public sealed class DomainEventProcessorWorker : BackgroundService
{
    private readonly DomainEventDispatcher _dispatcher;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DomainEventProcessorWorker> _logger;

    public DomainEventProcessorWorker(
        DomainEventDispatcher dispatcher,
        IServiceScopeFactory scopeFactory,
        ILogger<DomainEventProcessorWorker> logger)
    {
        _dispatcher = dispatcher ?? throw new ArgumentNullException(nameof(dispatcher));
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var evt in _dispatcher.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var eventType = evt.GetType();
                var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(eventType);
                var handlers = scope.ServiceProvider.GetServices(handlerType);

                foreach (var handler in handlers)
                {
                    if (handler is null) continue;

                    var method = handlerType.GetMethod(nameof(IDomainEventHandler<IDomainEvent>.HandleAsync))
                                 ?? handlerType.GetMethod("Handle");

                    if (method?.Invoke(handler, [evt, stoppingToken]) is Task task)
                    {
                        await task;
                    }
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Erro ao processar evento de domínio {EventType}", evt.GetType().Name);
            }
        }
    }
}