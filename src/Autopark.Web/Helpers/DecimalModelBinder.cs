using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Autopark.Web.Helpers;

/// <summary>
/// Приема десетични числа и със запетая (5,2), и с точка (5.2).
/// Стандартният механизъм на ASP.NET Core ползва българската култура и приема само запетая,
/// а потребителите често пишат точка. Регистрира се в Program.cs.
/// </summary>
public class DecimalModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (valueResult == ValueProviderResult.None)
        {
            return Task.CompletedTask;
        }

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueResult);
        var raw = valueResult.FirstValue?.Trim();

        if (string.IsNullOrEmpty(raw))
        {
            // Празно поле: за decimal? е null, за decimal – грешка „задължително“.
            if (Nullable.GetUnderlyingType(bindingContext.ModelType) != null)
            {
                bindingContext.Result = ModelBindingResult.Success(null);
            }
            else
            {
                bindingContext.ModelState.TryAddModelError(bindingContext.ModelName,
                    $"Полето „{bindingContext.ModelMetadata.GetDisplayName()}“ е задължително.");
            }

            return Task.CompletedTask;
        }

        var normalized = raw.Replace(" ", string.Empty).Replace(',', '.');
        if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
        {
            bindingContext.Result = ModelBindingResult.Success(value);
        }
        else
        {
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName,
                $"Полето „{bindingContext.ModelMetadata.GetDisplayName()}“ трябва да е число, напр. 5,6.");
        }

        return Task.CompletedTask;
    }
}

public class DecimalModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        var type = context.Metadata.ModelType;
        return type == typeof(decimal) || type == typeof(decimal?) ? new DecimalModelBinder() : null;
    }
}
