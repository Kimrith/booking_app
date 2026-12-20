using booking_app.Common.Database;
using booking_app.Common.Result;
using Dapper;
using MediatR;
using System.Data;

namespace booking_app.Modules.AccessControl.Query.GetUserRoleList;

public sealed class GetUserRoleListHandler(SqlConnectionFactory connectionFactory)
    : IRequestHandler<GetUserRoleListQuery, PagedResult<GetUserRoleListResponse>>
{
    public async Task<PagedResult<GetUserRoleListResponse>> Handle(
        GetUserRoleListQuery query,
        CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        var search = string.IsNullOrWhiteSpace(query.Search)
            ? null
            : query.Search.Trim();

        const string sql = "dbo.SP_USER_ROLE_GET_LIST";

        using var multi = await connection.QueryMultipleAsync(
            new CommandDefinition(
                sql,
                new
                {
                    PageNumber = query.PageNumber,
                    PageSize = query.PageSize,
                    UserId = query.UserId,
                    RoleId = query.RoleId,
                    Search = search
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken));

        var rows = await multi.ReadAsync<dynamic>();
        var items = rows.Select(row => new GetUserRoleListResponse
        {
            UserId = (int)row.user_id,
            RoleId = (int)row.role_id,
            RoleCode = (string)row.role_code,
            RoleName = (string)row.role_name,
            IsActive = (bool)row.is_active,
            CreateDate = (DateTime)row.create_date,
            CreateBy = (int?)row.create_by,
            UpdateDate = (DateTime?)row.update_date,
            UpdateBy = (int?)row.update_by,
            DeleteDate = (DateTime?)row.delete_date,
            DeleteBy = (int?)row.delete_by
        }).ToList();

        var totalCount = await multi.ReadFirstAsync<int>();

        return new PagedResult<GetUserRoleListResponse>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }
}
