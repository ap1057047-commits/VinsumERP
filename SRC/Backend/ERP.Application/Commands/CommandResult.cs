using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands;

// Command Result
public class CommandResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
}