using companyZITS.Api.Helpers;
using companyZITS.Core.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
public interface IValidationResponseFactory
{
    IActionResult Create(List<Error> errors);
}
public sealed class ValidationErrorResponse
{
    public string Title { get; init; } = "One or more validation errors occurred.";
    public int Status { get; init; } = StatusCodes.Status400BadRequest;
    public Dictionary<string, string[]> Errors { get; init; } = [];
}

public class ValidationResponseFactory : IValidationResponseFactory
{
    //private readonly IStringLocalizer _localizer;


    //public ValidationResponseFactory(IStringLocalizerFactory factory)
    //{
    //    _localizer = factory.Create(typeof(JsonStringLocalizerFactory));
    //}


    public IActionResult Create(List<Error> errors)
    {
        var validationErrors = errors
            .Select(error => new
            {
                error.Code,
                Message = error.Description
            })
            .GroupBy(x => x.Code)
            .ToDictionary(
                x => x.Key,
                x => x.Select(x => x.Message).ToArray());

        return new BadRequestObjectResult(new ValidationErrorResponse
        {
            Errors = validationErrors
        });
    }

    //private string GetErrorMessage(Error error)
    //{
    //    var localized = _localizer[error.Code];

    //    if (!localized.ResourceNotFound &&
    //        !string.IsNullOrWhiteSpace(localized.Value))
    //    {
    //        return localized.Value;
    //    }

    //    return error.Description;
    //}
}

