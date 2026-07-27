using ApiPc.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ApiPc.Filters;

public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _logger;

    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "[EXCEPTION] {Message}", context.Exception.Message);

        context.Result = context.Exception switch
        {
            NotFoundException => new ObjectResult(new { error = context.Exception.Message })
            {
                StatusCode = StatusCodes.Status404NotFound
            },
            _ => new ObjectResult(new { error = "Внутренняя ошибка сервера" })
            {
                StatusCode = StatusCodes.Status500InternalServerError
            }
        };

        context.ExceptionHandled = true;
    }
}