using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Inventory.Infrastructure.Data;

public static class DatabaseExtensions
{
    public static async Task<T?> QuerySingleOrDefaultAsync<T>(
        this DbContext context,
        string functionName,
        params object[] parameters)
        where T : class
    {
        var results = await QueryFunctionAsync<T>(
            context, functionName, parameters);

        return results.SingleOrDefault();
    }

    public static async Task<T> QuerySingleAsync<T>(
        this DbContext context,
        string functionName,
        params object[] parameters)
        where T : class
    {
        var results = await QueryFunctionAsync<T>(
            context, functionName, parameters);

        return results.Single();
    }

    public static async Task<List<T>> QueryListAsync<T>(
        this DbContext context,
        string functionName,
        params object[] parameters)
        where T : class
    {
        return await QueryFunctionAsync<T>(
            context, functionName, parameters);
    }

    private static async Task<List<T>> QueryFunctionAsync<T>(
        DbContext context,
        string functionName,
        object[] parameters)
        where T : class
    {
        if (!Regex.IsMatch(functionName, @"\A[a-z_][a-z0-9_]*\z"))
        {
            throw new ArgumentException("Invalid function name.");
        }

        var placeholders = string.Join(", ",
            parameters.Select((_, index) => $"{{{index}}}"));

        var sql = $"SELECT * FROM public.{functionName}({placeholders})";

        return await context.Set<T>()
            .FromSqlRaw(sql, parameters)
            .AsNoTracking()
            .ToListAsync();
    }
}