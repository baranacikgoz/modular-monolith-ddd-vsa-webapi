using System.Reflection;
using Common.Application.EventBus;
using Common.Application.Validation;
using Common.InterModuleRequests.Contracts;
using FluentValidation;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Common.Tests.Architecture;

#pragma warning disable CA1515 // Consider making public types internal

/// <summary>Rules of the rulebook that the compiled types decide.</summary>
public sealed class TypeRuleTests
{
    private static List<Type> Classes => SolutionAssemblies.All
        .SelectMany(SolutionAssemblies.LoadableTypes)
        .Where(type => type is { IsClass: true, IsAbstract: false })
        .ToList();

    [Fact]
    public void Endpoints_AreNotControllers()
    {
        Assert.DoesNotContain(Classes, type => type.IsAssignableTo(typeof(ControllerBase)));
    }

    [Fact]
    public void Consumers_DeriveFromTheTwoBaseHandlers()
    {
        var consumers = Classes.Where(type => Implements(type, typeof(IConsumer<>))).ToList();

        Assert.NotEmpty(consumers);
        Assert.DoesNotContain(consumers, type =>
            !DerivesFrom(type, typeof(IntegrationEventHandlerBase<>))
            && !DerivesFrom(type, typeof(InterModuleRequestHandler<,>)));
    }

    [Fact]
    public void EveryEndpointRequest_HasItsValidatorBesideIt()
    {
        var requests = Classes
            .Where(type => type.Name == "Request" && type.Namespace?.Contains(".Endpoints.", StringComparison.Ordinal) == true)
            .ToList();

        var missing = requests.Where(request =>
        {
            var validator = request.Assembly.GetType($"{request.Namespace}.RequestValidator");
            return validator is null
                   || !DerivesFrom(validator, typeof(CustomValidator<>))
                   || !validator.IsAssignableTo(typeof(IValidator<>).MakeGenericType(request));
        });

        Assert.NotEmpty(requests);
        Assert.Empty(missing.Select(request => request.FullName));
    }

    [Fact]
    public void PersistedTypes_AreNotBareClasses()
    {
        var persisted = Classes
            .SelectMany(PersistedBy)
            .Distinct()
            .ToList();

        // The outbox row is the one exception: it is the transport of the events, not a model of the domain.
        var bare = persisted.Where(type => type.BaseType == typeof(object) && type.Name != "OutboxMessage");

        Assert.NotEmpty(persisted);
        Assert.Empty(bare.Select(type => type.FullName));
    }

    /// <summary>The entity types a DbContext exposes or a configuration class maps.</summary>
    private static IEnumerable<Type> PersistedBy(Type type)
    {
        var sets = type.IsAssignableTo(typeof(DbContext))
            ? type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Select(property => property.PropertyType)
                .Where(property => property.IsGenericType && property.GetGenericTypeDefinition() == typeof(DbSet<>))
                .Select(property => property.GetGenericArguments()[0])
            : [];

        var mapped = type.ContainsGenericParameters
            ? []
            : type.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEntityTypeConfiguration<>))
                .Select(i => i.GetGenericArguments()[0]);

        return sets.Concat(mapped);
    }

    private static bool Implements(Type type, Type openInterface)
    {
        return type.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == openInterface);
    }

    private static bool DerivesFrom(Type type, Type openBase)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (current.IsGenericType && current.GetGenericTypeDefinition() == openBase)
            {
                return true;
            }
        }

        return false;
    }
}

#pragma warning restore CA1515
