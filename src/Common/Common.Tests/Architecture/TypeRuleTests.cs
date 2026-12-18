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
    public void Consumers_ShareNeitherAClassNameNorAQueueName()
    {
        var consumers = Classes.Where(type => Implements(type, typeof(IConsumer<>))).ToList();

        // The queue is named after the class (a "Consumer" suffix dropped), and so is the idempotency cache key.
        Assert.NotEmpty(consumers);
        Assert.Empty(SharedBy(consumers, type => type.Name));
        Assert.Empty(SharedBy(consumers, QueueName));
    }

    [Fact]
    public void ModuleDbContexts_UseTheModulesNameAsTheirDefaultSchema()
    {
        var contexts = Classes
            .Where(type => type.IsAssignableTo(typeof(DbContext))
                           && SolutionAssemblies.ModuleNames.Contains(ModuleOf(type)))
            .ToList();

        Assert.NotEmpty(contexts);
        Assert.All(contexts, type => Assert.Equal(ModuleOf(type), DefaultSchemaOf(type)));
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

    private static string ModuleOf(Type type)
    {
        return type.Assembly.GetName().Name!.Split('.')[0];
    }

    /// <summary>The schema of the context's model. Building a model needs the options alone and connects nowhere.</summary>
    private static string? DefaultSchemaOf(Type context)
    {
        var builder = (DbContextOptionsBuilder)Activator.CreateInstance(typeof(DbContextOptionsBuilder<>).MakeGenericType(context))!;
        var options = builder.UseNpgsql("Host=unused").Options;
        var constructor = context.GetConstructors().Single();
        var arguments = constructor.GetParameters()
            .Select(parameter => parameter.ParameterType.IsInstanceOfType(options) ? (object)options : null)
            .ToArray();

        using var instance = (DbContext)constructor.Invoke(arguments);
        return instance.Model.GetDefaultSchema();
    }

    private static string QueueName(Type consumer)
    {
        var name = typeof(IEndpointNameFormatter).GetMethod(nameof(IEndpointNameFormatter.Consumer))!.MakeGenericMethod(consumer);
        return (string)name.Invoke(DefaultEndpointNameFormatter.Instance, null)!;
    }

    private static IEnumerable<string> SharedBy(IEnumerable<Type> types, Func<Type, string> name)
    {
        return types
            .GroupBy(name, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => $"{group.Key}: {string.Join(", ", group.Select(type => type.FullName))}");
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
