using MediatR;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using Microsoft.EntityFrameworkCore;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers;

public class SearchMenuQueryHandler : IRequestHandler<SearchMenuQuery, ApiResponse<List<MenuSearchResponse>>>
{
    private readonly ERPContext _context;

    public SearchMenuQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<List<MenuSearchResponse>>> Handle(SearchMenuQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var results = new List<MenuSearchResponse>();
            var connection = _context.Database.GetDbConnection();
            var command = connection.CreateCommand();
            
            command.CommandText = @"
                SELECT TOP 20 
                    CONCAT(
                        (SELECT TOP 1 B.MENU_DISPLAY_NAME 
                         FROM MENU_MAST B 
                         WHERE A.main_menu=B.main_menu 
                           AND B.sub_menu=0 AND B.sub_menu_child=0),
                        ' | ', A.[Menu_Display_Name]
                    ) as text,
                    A.form_url
                FROM MENU_MAST A
                WHERE A.menu_status='ENABLE' 
                  AND A.Menu_Display_Name LIKE @prefix
                  AND A.sub_menu>0 AND A.sub_menu_child>0";

            var parameter = command.CreateParameter();
            parameter.ParameterName = "@prefix";
            parameter.Value = $"%{request.Prefix}%";
            command.Parameters.Add(parameter);

            await _context.Database.OpenConnectionAsync(cancellationToken);
            var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                results.Add(new MenuSearchResponse
                {
                    // Text = reader.GetString("text"),
                    // FormUrl = reader.GetString("form_url")
                    Text = reader["text"].ToString() ?? string.Empty,
                    FormUrl = reader["form_url"].ToString() ?? string.Empty
                });
            }

            reader.Dispose();

            return new ApiResponse<List<MenuSearchResponse>>
            {
                Success = true,
                Data = results,
                Message = "Menu search completed successfully"
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<List<MenuSearchResponse>>
            {
                Success = false,
                Message = $"Server error: {ex.Message}"
            };
        }
    }
}