using Microsoft.EntityFrameworkCore.Metadata;
using static Npgsql.NameTranslation.NpgsqlSnakeCaseNameTranslator;

#pragma warning disable CA1812

namespace Mqtt.Server.Identity.PostgreSQL;

internal sealed class SnakeCaseNamingConvention :
    IEntityTypeAddedConvention, IEntityTypeAnnotationChangedConvention,
    IPropertyAddedConvention, IPropertyAnnotationChangedConvention,
    IComplexTypeAnnotationChangedConvention,
    IComplexPropertyAnnotationChangedConvention,
    IIndexAddedConvention, IIndexAnnotationChangedConvention,
    IKeyAddedConvention, IKeyAnnotationChangedConvention,
    IForeignKeyAddedConvention, IForeignKeyAnnotationChangedConvention,
    ITriggerAddedConvention
{
    #region Process entity types

    void IEntityTypeAddedConvention.ProcessEntityTypeAdded(IConventionEntityTypeBuilder entityTypeBuilder,
        IConventionContext<IConventionEntityTypeBuilder> context)
    {
        if (entityTypeBuilder.Metadata is var metadata && metadata.GetTableName() is { } tableName)
        {
            entityTypeBuilder.ToTable(ConvertToSnakeCase(tableName));
        }
    }

    void IEntityTypeAnnotationChangedConvention.ProcessEntityTypeAnnotationChanged(
        IConventionEntityTypeBuilder entityTypeBuilder,
        string name, IConventionAnnotation? annotation, IConventionAnnotation? oldAnnotation,
        IConventionContext<IConventionAnnotation> context)
    {
        switch (annotation)
        {
            case { Name: RelationalAnnotationNames.TableName, Value: string tableName }:
                if (annotation.GetConfigurationSource() is not ConfigurationSource.Convention)
                {
                    entityTypeBuilder.Metadata.SetTableName(ConvertToSnakeCase(tableName));
                }

                // Try to rename primary key, if it exists and has no explicit name assigned
                if (entityTypeBuilder.Metadata.FindPrimaryKey() is { } primaryKey
                    && primaryKey.GetDefaultName() is { } defaultName)
                {
                    primaryKey.Builder.HasName(ConvertToSnakeCase(defaultName));
                }

                // Try to rename implicitely named indexes
                foreach (var index in entityTypeBuilder.Metadata.GetIndexes())
                {
                    if (index.GetDefaultDatabaseName() is { } defaultDatabaseName)
                    {
                        index.Builder.HasDatabaseName(ConvertToSnakeCase(defaultDatabaseName));
                    }
                }

                // Try to rename implicitely named foreign keys
                foreach (var foreignKey in entityTypeBuilder.Metadata.GetForeignKeys())
                {
                    if (foreignKey.GetDefaultName() is { } defaultForeignKeyName)
                    {
                        foreignKey.Builder.HasConstraintName(ConvertToSnakeCase(defaultForeignKeyName));
                    }
                }

                break;

            case { Name: RelationalAnnotationNames.ContainerColumnName, Value: string containerColumnName }:
                entityTypeBuilder.HasNoAnnotation(RelationalAnnotationNames.TableName);
                entityTypeBuilder.HasNoAnnotation(RelationalAnnotationNames.Schema);

                entityTypeBuilder.Metadata.SetContainerColumnName(ConvertToSnakeCase(containerColumnName));

                foreach (var property in entityTypeBuilder.Metadata.GetProperties())
                {
                    var propertyBuilder = property.Builder;
                    propertyBuilder.HasNoAnnotation(RelationalAnnotationNames.ColumnName);
                    if (propertyBuilder.Metadata.GetJsonPropertyName() is { } jsonPropertyName)
                    {
                        propertyBuilder.HasJsonPropertyName(ConvertToSnakeCase(jsonPropertyName));
                    }
                }

                break;
        }
    }

    #endregion Process entity types

    #region Process properties

    void IPropertyAddedConvention.ProcessPropertyAdded(IConventionPropertyBuilder propertyBuilder,
        IConventionContext<IConventionPropertyBuilder> context)
    {
        if (propertyBuilder.Metadata is var metadata && metadata.GetColumnName() is { } columnName)
        {
            propertyBuilder.HasColumnName(ConvertToSnakeCase(columnName));
        }
    }

    void IPropertyAnnotationChangedConvention.ProcessPropertyAnnotationChanged(
        IConventionPropertyBuilder propertyBuilder,
        string name, IConventionAnnotation? annotation, IConventionAnnotation? oldAnnotation,
        IConventionContext<IConventionAnnotation> context)
    {
        if (annotation is { Value: string value } && annotation.GetConfigurationSource() is not ConfigurationSource.Convention)
        {
            switch (name)
            {
                case RelationalAnnotationNames.ColumnName:
                    propertyBuilder.Metadata.SetColumnName(ConvertToSnakeCase(value));
                    break;
                case RelationalAnnotationNames.JsonPropertyName:
                    propertyBuilder.Metadata.SetJsonPropertyName(ConvertToSnakeCase(value));
                    break;
            }
        }
    }

    #endregion Process properties

    #region Process complex types

    void IComplexTypeAnnotationChangedConvention.ProcessComplexTypeAnnotationChanged(
        IConventionComplexTypeBuilder complexTypeBuilder,
        string name, IConventionAnnotation? annotation, IConventionAnnotation? oldAnnotation,
        IConventionContext<IConventionAnnotation> context)
    {
        if (annotation is { Name: RelationalAnnotationNames.ContainerColumnName, Value: string value }
            && complexTypeBuilder.Metadata is var metadata)
        {
#if NET10_0_OR_GREATER
            if (annotation.GetConfigurationSource() is not ConfigurationSource.Convention)
            {
                complexTypeBuilder.Metadata.SetContainerColumnName(ConvertToSnakeCase(value));
            }
#endif

            foreach (var property in metadata.GetProperties())
            {
                var propertyBuilder = property.Builder;
                propertyBuilder.HasNoAnnotation(RelationalAnnotationNames.ColumnName);
                if (propertyBuilder.Metadata.GetJsonPropertyName() is { } jsonPropertyName)
                {
                    propertyBuilder.HasJsonPropertyName(ConvertToSnakeCase(jsonPropertyName));
                }
            }
        }
    }

    #endregion Process complex types

    #region Process complex properties

    void IComplexPropertyAnnotationChangedConvention.ProcessComplexPropertyAnnotationChanged(
        IConventionComplexPropertyBuilder propertyBuilder,
        string name, IConventionAnnotation? annotation, IConventionAnnotation? oldAnnotation,
        IConventionContext<IConventionAnnotation> context)
    {
#if NET10_0_OR_GREATER
        if (annotation is { Name: RelationalAnnotationNames.JsonPropertyName, Value: string value }
            && annotation.GetConfigurationSource() is not ConfigurationSource.Convention)
        {
            propertyBuilder.Metadata.SetJsonPropertyName(ConvertToSnakeCase(value));
        }
#endif
    }

    #endregion Process complex properties

    #region Process database indices

    void IIndexAddedConvention.ProcessIndexAdded(IConventionIndexBuilder indexBuilder,
        IConventionContext<IConventionIndexBuilder> context)
    {
        if (indexBuilder.Metadata is var metadata && metadata.GetDatabaseName() is { } databaseName)
        {
            indexBuilder.HasDatabaseName(ConvertToSnakeCase(databaseName));
        }
    }

    void IIndexAnnotationChangedConvention.ProcessIndexAnnotationChanged(
        IConventionIndexBuilder indexBuilder,
        string name, IConventionAnnotation? annotation, IConventionAnnotation? oldAnnotation,
        IConventionContext<IConventionAnnotation> context)
    {
        if (annotation is { Name: RelationalAnnotationNames.Name, Value: string databaseName }
            && annotation.GetConfigurationSource() is not ConfigurationSource.Convention)
        {
            indexBuilder.Metadata.SetDatabaseName(ConvertToSnakeCase(databaseName));
        }
    }

    #endregion

    #region Process keys

    void IKeyAddedConvention.ProcessKeyAdded(IConventionKeyBuilder keyBuilder,
        IConventionContext<IConventionKeyBuilder> context)
    {
        if (keyBuilder.Metadata is var metadata && metadata.GetName() is { } name)
        {
            keyBuilder.HasName(ConvertToSnakeCase(name));
        }
    }

    void IKeyAnnotationChangedConvention.ProcessKeyAnnotationChanged(
        IConventionKeyBuilder keyBuilder,
        string name, IConventionAnnotation? annotation, IConventionAnnotation? oldAnnotation,
        IConventionContext<IConventionAnnotation> context)
    {
        if (annotation is { Name: RelationalAnnotationNames.Name, Value: string keyName }
            && annotation.GetConfigurationSource() is not ConfigurationSource.Convention)
        {
            keyBuilder.Metadata.SetName(ConvertToSnakeCase(keyName));
        }
    }

    #endregion Process keys

    #region Process foreign keys

    void IForeignKeyAddedConvention.ProcessForeignKeyAdded(IConventionForeignKeyBuilder foreignKeyBuilder,
        IConventionContext<IConventionForeignKeyBuilder> context)
    {
        if (foreignKeyBuilder.Metadata is var metadata && metadata.GetConstraintName() is { } name)
        {
            foreignKeyBuilder.HasConstraintName(ConvertToSnakeCase(name));
        }
    }

    void IForeignKeyAnnotationChangedConvention.ProcessForeignKeyAnnotationChanged(
        IConventionForeignKeyBuilder relationshipBuilder,
        string name, IConventionAnnotation? annotation, IConventionAnnotation? oldAnnotation,
        IConventionContext<IConventionAnnotation> context)
    {
        if (annotation is { Name: RelationalAnnotationNames.Name, Value: string constraintName }
            && annotation.GetConfigurationSource() is not ConfigurationSource.Convention)
        {
            relationshipBuilder.Metadata.SetConstraintName(ConvertToSnakeCase(constraintName));
        }
    }

    #endregion Process foreign keys

    #region Process triggers

    void ITriggerAddedConvention.ProcessTriggerAdded(IConventionTriggerBuilder triggerBuilder,
        IConventionContext<IConventionTriggerBuilder> context)
    {
        if (triggerBuilder.Metadata is var metadata && metadata.GetDatabaseName() is { } name)
        {
            triggerBuilder.HasDatabaseName(ConvertToSnakeCase(name));
        }
    }

    #endregion Process triggers
}