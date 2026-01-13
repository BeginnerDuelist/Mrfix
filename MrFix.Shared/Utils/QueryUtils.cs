namespace MrFix.Shared.Utils;

using LinqKit;
using Microsoft.EntityFrameworkCore;
using MrFix.Shared.Models.Tables;
using MrFix.Shared.Models.Tables.Base;
using System.Linq.Expressions;

public static class QueryUtils
{
    /// <summary>
    /// Joins entities with Users table to get the FullName of the user who last updated or created the entity.
    /// Uses UpdatedBy if available, otherwise falls back to CreatedBy.
    /// </summary>
    /// <typeparam name="TEntity">Entity type that inherits from BaseTable</typeparam>
    /// <typeparam name="TResult">Result entity type</typeparam>
    /// <param name="query">Queryable collection of entities</param>
    /// <param name="users">Queryable collection of Users</param>
    /// <param name="resultSelector">Function to create the result entity from the entity and user FullName (can be null)</param>
    /// <returns>Queryable collection of result entities with user information</returns>
    public static IQueryable<TResult> WithUserInfo<TEntity, TResult>(
        this IQueryable<TEntity> query,
        IQueryable<User> users,
        Expression<Func<TEntity, string?, TResult>> resultSelector)
        where TEntity : BaseTable
    {
        return query
            .AsNoTracking()
            .LeftJoin(
                users,
                entity => entity.UpdatedBy ?? entity.CreatedBy,
                user => user.UserId,
                (entity, user) => new
                {
                    Entity = entity, 
                    FullName = user != null ? user.FullName : null
                }
            )
            .AsExpandable()
            .Select(e => resultSelector.Invoke(e.Entity, e.FullName));
    }
}

