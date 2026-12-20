using booking_app.Common.Database;
using booking_app.Common.Result;
using Dapper;
using MediatR;
using System.Data;

namespace booking_app.Modules.AccessControl.Query.GetRoleList;

public sealed class GetRoleListHandler(SqlConnectionFactory connectionFactory)
    : IRequestHandler<GetRoleListQuery, PagedResult<GetRoleListResponse>>
{
    public async Task<PagedResult<GetRoleListResponse>> Handle(
        GetRoleListQuery query,
        CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        var search = string.IsNullOrWhiteSpace(query.Search)
            ? null
            : query.Search.Trim();

        var sql = @"dbo.SP_ROLE_GET_LIST";

        using var multi = await connection.QueryMultipleAsync(
            new CommandDefinition(
                sql,
                new
                {
                    PageNumber = query.PageNumber,
                    PageSize = query.PageSize,
                    Search = search
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));

        var rows = await multi.ReadAsync<dynamic>();
        var items = rows.Select(row => new GetRoleListResponse(
            (int)row.id,
            (string)row.code,
            (string)row.name,
            (string?)row.description,
            (bool)row.is_active,
            (DateTime)row.create_date,
            (int?)row.create_by,
            (DateTime?)row.update_date,
            (int?)row.update_by,
            (DateTime?)row.delete_date,
            (int?)row.delete_by)).ToList();

        var totalCount = await multi.ReadFirstAsync<int>();

        return new PagedResult<GetRoleListResponse>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }
}
