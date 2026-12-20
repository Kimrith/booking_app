using booking_app.Common.Database;
using booking_app.Common.Result;
using Dapper;
using MediatR;
using System.Data;

namespace booking_app.Modules.AccessControl.Query.GetUserPermissionList;

public sealed class GetUserPermissionListHandler(SqlConnectionFactory connectionFactory)
    : IRequestHandler<GetUserPermissionListQuery, PagedResult<GetUserPermissionListResponse>>
{
    public async Task<PagedResult<GetUserPermissionListResponse>> Handle(
        GetUserPermissionListQuery query,
        CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        var search = string.IsNullOrWhiteSpace(query.Search)
            ? null
            : query.Search.Trim();

        const string sql = "dbo.SP_USER_PERMISSION_GET_LIST";

        using var multi = await connection.QueryMultipleAsync(
            new CommandDefinition(
                sql,
                new
                {
                    PageNumber = query.PageNumber,
                    PageSize = query.PageSize,
                    UserId = query.UserId,
                    PermissionId = query.PermissionId,
                    IsGranted = query.IsGranted,
                    Search = search
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));

        var rows = await multi.ReadAsync<dynamic>();
        var items = rows.Select(row => new GetUserPermissionListResponse
        {
            UserId = (int)row.user_id,
            PermissionId = (int)row.permission_id,
            PermissionCode = (string)row.permission_code,
            PermissionName = (string)row.permission_name,
            Module = (string?)row.module,
            IsGranted = (bool)row.is_granted,
            IsActive = (bool)row.is_active,
            CreateDate = (DateTime)row.create_date,
            CreateBy = (int?)row.create_by,
            UpdateDate = (DateTime?)row.update_date,
            UpdateBy = (int?)row.update_by,
            DeleteDate = (DateTime?)row.delete_date,
            DeleteBy = (int?)row.delete_by
        }).ToList();

        var totalCount = await multi.ReadFirstAsync<int>();

        return new PagedResult<GetUserPermissionListResponse>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }
}
