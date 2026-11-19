using System.Collections.Concurrent;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.AspNetCore.Components.Rendering;

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace Microsoft.AspNetCore.Components.Forms;
#pragma warning restore IDE0130 // Namespace does not match folder structure

public sealed class DisplayName<TValue> : IComponent
{
    private RenderHandle renderHandle;

    private Expression<Func<TValue>>? previousFieldAccessor;

    private string? displayName;

    [Parameter]
    [EditorRequired]
    public Expression<Func<TValue>>? For { get; set; }

    void IComponent.Attach(RenderHandle renderHandle) => this.renderHandle = renderHandle;

    Task IComponent.SetParametersAsync(ParameterView parameters)
    {
        parameters.SetParameterProperties(this);
        if (For is null)
        {
            throw new InvalidOperationException($"{GetType()} requires a value for the {"For"} parameter.");
        }

        if (For != previousFieldAccessor)
        {
            var displayName = ExpressionMemberAccessor.GetDisplayName(For);
            if (displayName != this.displayName)
            {
                this.displayName = displayName;
                renderHandle.Render(BuildRenderTree);
            }

            previousFieldAccessor = For;
        }

        return Task.CompletedTask;
    }

    private void BuildRenderTree(RenderTreeBuilder builder) => builder.AddContent(0, displayName);
}

internal static class ExpressionMemberAccessor
{
    private static readonly ConcurrentDictionary<(MemberInfo Member, string CultureName), string> cache = new();

    public static string GetDisplayName(MemberInfo member)
    {
        ArgumentNullException.ThrowIfNull(member);
        return cache.GetOrAdd((member, CultureInfo.CurrentUICulture.Name), key =>
        {
            var displayAttribute = key.Member.GetCustomAttribute<DisplayAttribute>();
            if (displayAttribute is not null)
            {
                var name = displayAttribute.GetName();
                if (name is not null)
                {
                    return name;
                }
            }

            var displayNameAttribute = key.Member.GetCustomAttribute<DisplayNameAttribute>();
            return (displayNameAttribute?.DisplayName is not null)
                ? displayNameAttribute.DisplayName
                : key.Member.Name;
        });
    }

    public static string GetDisplayName<TValue>(Expression<Func<TValue>> accessor)
    {
        ArgumentNullException.ThrowIfNull(accessor);
        return GetDisplayName(GetMemberInfo(accessor));
    }

    private static MemberInfo GetMemberInfo<TValue>(Expression<Func<TValue>> accessor)
    {
        ArgumentNullException.ThrowIfNull(accessor);
        return GetMemberInfo(accessor.Body, out var normalizedAccessorBody)
            ?? throw new ArgumentException("The provided expression contains a "
                + normalizedAccessorBody.GetType().Name
                + " which is not supported. Only simple member accessors (fields, properties) of an object are supported.");
    }

    private static MemberInfo? GetMemberInfo(Expression accessorBody, out Expression normalizedAccessorBody)
    {
        normalizedAccessorBody = accessorBody;
        if (normalizedAccessorBody is UnaryExpression { NodeType: ExpressionType.Convert } unaryExpression)
        {
            var type = unaryExpression.Type;
            if (type == typeof(object))
            {
                normalizedAccessorBody = unaryExpression.Operand;
            }
        }

        return normalizedAccessorBody is MemberExpression memberExpression ? memberExpression.Member : null;
    }
}