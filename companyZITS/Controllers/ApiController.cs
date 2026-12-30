using companyZITS.Api.Helpers;
using companyZITS.Core.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace companyZITS.Api.Controllers;

[ApiController]
public abstract class ApiController : ControllerBase
{
    private IStringLocalizer? _localizer;

    protected IStringLocalizer Localizer => _localizer ??= HttpContext.RequestServices.GetRequiredService<IStringLocalizerFactory>().Create(typeof(JsonStringLocalizerFactory));

    protected int GetUserTypeId() => GetIntClaim("userTypeId");
    protected int GetUserId() => GetIntClaim("uid");
    protected int GetMenuId() => GetIntClaim("menuId");

    private int GetIntClaim(string claimType)
    {
        var value = User.FindFirst(claimType)?.Value;
        return int.TryParse(value, out var parsed) ? parsed : 0;
    }

    protected ActionResult Problem(IReadOnlyList<Error> errors)
    {
        if (errors.Count == 0)
            return Problem();

        if (errors.All(error => error.Type == ErrorKind.Validation))
            return ValidationProblem(errors);

        return Problem(errors[0]);
    }

    private ObjectResult Problem(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorKind.Conflict => StatusCodes.Status409Conflict,
            ErrorKind.Validation => StatusCodes.Status400BadRequest,
            ErrorKind.NotFound => StatusCodes.Status404NotFound,
            ErrorKind.Unauthorized => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError
        };

        return Problem(statusCode: statusCode, title: GetErrorMessage(error));
    }

    private ActionResult ValidationProblem(IReadOnlyList<Error> errors)
    {
        var validationErrors = errors
            .GroupBy(error => error.Code)
            .ToDictionary(
                group => group.Key,
                group => group.Select(GetErrorMessage).ToArray()
            );

        return BadRequest(new ValidationProblemDetails(validationErrors)
        {
            Title = Localizer["ValidationErrorsTitle"].ResourceNotFound
                ? "One or more validation errors occurred."
                : Localizer["ValidationErrorsTitle"].Value,
            Status = StatusCodes.Status400BadRequest
        });
    }

    private string GetErrorMessage(Error error)
    {
        var localized = Localizer[error.Code];

        return !localized.ResourceNotFound &&
               !string.IsNullOrWhiteSpace(localized.Value) &&
               localized.Value != error.Code
            ? localized.Value
            : error.Description;
    }
}