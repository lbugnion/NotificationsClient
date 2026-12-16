using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Notifications.Endpoint;

public class GetVersion
{
    private const string Version = "2.0.0";

    private readonly ILogger<GetVersion> _logger;

    public GetVersion(ILogger<GetVersion> logger)
    {
        _logger = logger;
    }

    [Function(nameof(GetVersion))]
    public IActionResult Run(
        [HttpTrigger(
            AuthorizationLevel.Function, 
            "get",
            Route = "version")] 
        HttpRequest req)
    {
        return new OkObjectResult(Version);
    }
}