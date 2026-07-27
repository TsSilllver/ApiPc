using Microsoft.AspNetCore.Mvc.Filters;

namespace ApiPc.Filters;

public class LoggingActionFilter : IActionFilter
{
    private readonly ILogger<LoggingActionFilter> _logger;

    public LoggingActionFilter(ILogger<LoggingActionFilter> logger)
    {
        _logger = logger;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        _logger.LogInformation(
            "[REQUEST] {Method} {Path}",
            context.HttpContext.Request.Method,
            context.HttpContext.Request.Path);
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        _logger.LogInformation(
            "[RESPONSE] Status: {StatusCode}",
            context.HttpContext.Response.StatusCode);
    }
}