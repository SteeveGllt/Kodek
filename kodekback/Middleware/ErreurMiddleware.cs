using kodekback.Domain.Exceptions;

namespace kodekback.Middleware;

public class ErreurMiddleware
{
    private readonly RequestDelegate _requestDelegate;
    private readonly ILogger<ErreurMiddleware> _logger;
    public ErreurMiddleware(RequestDelegate requestDelegate, ILogger<ErreurMiddleware> logger)
    {
        _requestDelegate = requestDelegate;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _requestDelegate(httpContext);
        }
        catch (EmailDejaUtiliseException ex)
        {
            await EcrireErreurAsync(httpContext, StatusCodes.Status409Conflict, ex.Message);
        }
        catch (EmailOuMotDePasseInvalideException ex)
        {
            await EcrireErreurAsync(httpContext, StatusCodes.Status401Unauthorized, ex.Message);
        }
        catch (CompteIntrouvableException ex)
        {
            await EcrireErreurAsync(httpContext, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (EnveloppeIntrouvableException ex)
        {
            await EcrireErreurAsync(httpContext, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (BudgetIntrouvableException ex)
        {
            await EcrireErreurAsync(httpContext, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (BudgetDejaExistantException ex)
        {
            await EcrireErreurAsync(httpContext, StatusCodes.Status409Conflict, ex.Message);
        }
        catch (RevenuIntrouvableException ex)
        {
            await EcrireErreurAsync(httpContext, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (DepenseIntrouvableException ex)
        {
            await EcrireErreurAsync(httpContext, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (EcheanceIntrouvableException ex)
        {
            await EcrireErreurAsync(httpContext, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (EcheanceDejaPreleveeException ex)
        {
            await EcrireErreurAsync(httpContext, StatusCodes.Status409Conflict, ex.Message);
        }
        catch (VirementIntrouvableException ex)
        {
            await EcrireErreurAsync(httpContext, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (TransfertIntrouvableException ex)
        {
            await EcrireErreurAsync(httpContext, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (TransfertEntreComptesException ex)
        {
            await EcrireErreurAsync(httpContext, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (CompteNonSupprimableException ex)
        {
            await EcrireErreurAsync(httpContext, StatusCodes.Status409Conflict, ex.Message);
        }
        catch (EnveloppeNonSupprimableException ex)
        {
            await EcrireErreurAsync(httpContext, StatusCodes.Status409Conflict, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur non gérée");
            await EcrireErreurAsync(httpContext, StatusCodes.Status500InternalServerError, "Une erreur interne est survenue");
        }
    }

    private static async Task EcrireErreurAsync(HttpContext httpContext, int codeHttp, string message)
    {
        httpContext.Response.StatusCode = codeHttp;
        await httpContext.Response.WriteAsJsonAsync(new { status = codeHttp, message });
    }
}