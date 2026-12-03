using System.ComponentModel.DataAnnotations;

namespace Nextudy.Infrastructure;

/// <summary>Property-level check that a DateTime is later than another DateTime property (runs even when other fields are invalid).</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class DateAfterAttribute(string otherProperty) : ValidationAttribute("End time must be later than the start time.")
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is not DateTime end) return ValidationResult.Success;
        var other = context.ObjectType.GetProperty(otherProperty)?.GetValue(context.ObjectInstance);
        return other is DateTime start && end <= start
            ? new ValidationResult(ErrorMessageString, context.MemberName is null ? null : [context.MemberName])
            : ValidationResult.Success;
    }
}
