using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using Terrasoft.Core;
using Terrasoft.Core.DB;
using Terrasoft.Core.Entities;

namespace Expertus.Creatio.Core.Extensions;

public static class EntitySchemaQueryExtensions
{
    private static readonly Func<EntitySchemaQuery, UserConnection, EntitySchemaQueryOptions, Task<EntityCollection>> _getEntityCollectionAsync;

    static EntitySchemaQueryExtensions()
    {
        var instanceParam = Expression.Parameter(typeof(EntitySchemaQuery), "instance");
        var userConnParam = Expression.Parameter(typeof(UserConnection), "userConnection");
        var optionsParam = Expression.Parameter(typeof(EntitySchemaQueryOptions), "options");

        var methodInfo = typeof(EntitySchemaQuery).GetMethod(
            "GetEntityCollectionAsync",
            BindingFlags.Instance | BindingFlags.NonPublic,
            null,
            [typeof(UserConnection), typeof(EntitySchemaQueryOptions)],
            null)!;

        var callExpr = Expression.Call(instanceParam, methodInfo, userConnParam, optionsParam);

        _getEntityCollectionAsync = Expression.Lambda<Func<EntitySchemaQuery, UserConnection, EntitySchemaQueryOptions, Task<EntityCollection>>>(
            callExpr, instanceParam, userConnParam, optionsParam)
            .Compile();
    }

    public static async Task<EntityCollection> GetEntityCollectionAsync(
        this EntitySchemaQuery esq,
        UserConnection userConnection,
        int rowCount,
        int offset)
    {
        var options = new EntitySchemaQueryOptions
        {
            PageableRowCount = rowCount,
            RowsOffset = offset,
            PageableDirection = PageableSelectDirection.First,
            PageableConditionValues = new Dictionary<string, object>()
        };

        var entities = await _getEntityCollectionAsync(esq, userConnection, options);
        return entities;
    }
}
