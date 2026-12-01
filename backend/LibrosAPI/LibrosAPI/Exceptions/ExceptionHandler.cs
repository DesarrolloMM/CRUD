using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc

namespace LibrosAPI.Exceptions;

public class ExceptionHandler: IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public ExceptionHandler(IproblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool>TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, title) = exception switch
        {
            IdDuplicadoException => (StatusCodes.Status409Conflict, "Id duplicado"),
            LibroNoEncontradoException => (StatusCodes.Status404NotFound, "No encontrado"),
            _ => (0, "")
        };

        if (status == 0) return false;

        context.Response.StatusCode = status;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext{
            HttpContext = context,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = exception.Message
            }
        });
    
    }
}
