using System.ComponentModel.DataAnnotations;

namespace ProductsApi.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class NotWhiteSpaceAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
        => value is string s && !string.IsNullOrWhiteSpace(s);
}