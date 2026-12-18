using Common.Application.Validation;
using FluentValidation;

namespace Common.Application.Options;

/// <summary>The PostgreSQL connection.</summary>
public class DatabaseOptions
{
    [SecretSetting]
    public required string ConnectionString { get; set; }
}

public class DatabaseOptionsValidator : CustomValidator<DatabaseOptions>
{
    public DatabaseOptionsValidator()
    {
        RuleFor(o => o.ConnectionString)
            .NotEmpty()
            .WithMessage("ConnectionString must not be empty.");
    }
}
