using companyZITS.Core.Results;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace companyZITS.Api.Filters;
public class ValidationFilter : IAsyncActionFilter
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IValidationResponseFactory _responseFactory;


    public ValidationFilter(
        IServiceProvider serviceProvider,
        IValidationResponseFactory responseFactory)
    {
        _serviceProvider = serviceProvider;
        _responseFactory = responseFactory;
    }


    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument == null || argument is IFormFile || argument is IEnumerable<IFormFile>)
                continue;


            var validatorType = typeof(IValidator<>)
                .MakeGenericType(argument.GetType());


            var validator = _serviceProvider
                .GetService(validatorType) as IValidator;


            if (validator == null)
                continue;


            var result = await validator.ValidateAsync(
                new ValidationContext<object>(argument));


            if (!result.IsValid)
            {
                var errors = result.Errors
                    .Select(error =>
                        Error.Validation(
                            error.PropertyName,
                            error.ErrorMessage))
                    .ToList();

                context.Result = _responseFactory.Create(errors);
                return;
            }
        }


        await next();
    }
}