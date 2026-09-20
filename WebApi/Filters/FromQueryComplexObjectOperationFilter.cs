using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

public class FromQueryComplexObjectOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var complexParameters = context.MethodInfo.GetParameters()
            .Where(p => p.GetCustomAttribute<FromQueryAttribute>() != null && !IsSimpleType(p.ParameterType))
            .ToList();

        foreach (var parameter in complexParameters)
        {
            var propertyNames = parameter.ParameterType
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Select(p => p.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            operation.Parameters = operation.Parameters
                .Where(p => p.In != ParameterLocation.Query || !propertyNames.Contains(p.Name))
                .ToList();

            operation.Parameters.Add(new OpenApiParameter
            {
                Name = parameter.Name!,
                In = ParameterLocation.Query,
                Required = false,
                Style = ParameterStyle.Form,
                Explode = true,
                Schema = context.SchemaGenerator.GenerateSchema(
                    parameter.ParameterType,
                    context.SchemaRepository)
            });
        }
    }

    private static bool IsSimpleType(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;

        return type.IsPrimitive
               || type.IsEnum
               || type == typeof(string)
               || type == typeof(decimal)
               || type == typeof(DateTime)
               || type == typeof(DateTimeOffset)
               || type == typeof(TimeSpan)
               || type == typeof(Guid)
               || type == typeof(Uri);
    }
}