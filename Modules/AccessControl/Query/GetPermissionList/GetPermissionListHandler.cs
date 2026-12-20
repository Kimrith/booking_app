using booking_app.Common.Database;
using booking_app.Common.Result;
using Dapper;
using MediatR;
using System.Data;

namespace booking_app.Modules.AccessControl.Query.GetPermissionList;

public sealed class GetPermissionListHandler(SqlConnectionFactory connectionFactory)
    : IRequestHandler<GetPermissionQuery, PagedResult<GetPermissionListResponse>>
{
    public async Task<PagedResult<GetPermissionListResponse>> Handle(
        GetPermissionQuery query,
        CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        var search = string.IsNullOrWhiteSpace(query.Search)
            ? null
            : query.Search.Trim();

        const string sql = "dbo.SP_PERMISSION_GET_LIST";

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
        var items = rows.Select(row => new GetPermissionListResponse
        {
            Id = (int)row.id,
            Code = (string)row.code,
            Name = (string)row.name,
            Module = (string?)row.module,
            Description = (string?)row.description,
            IsActive = (bool)row.is_active,
            CreateDate = (DateTime)row.create_date,
            CreateBy = (int?)row.create_by,
            UpdateDate = (DateTime?)row.update_date,
            UpdateBy = (int?)row.update_by,
            DeleteDate = (DateTime?)row.delete_date,
            DeleteBy = (int?)row.delete_by
        }).ToList();

        var totalCount = await multi.ReadFirstAsync<int>();

        return new PagedResult<GetPermissionListResponse>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }
}
