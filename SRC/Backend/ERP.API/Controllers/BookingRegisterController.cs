using System;
using System.Data;
using System.Text;
using ERP.Application.Queries.BookingRegister;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingRegisterController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BookingRegisterController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("SearchCustomers")]
        public IActionResult SearchCustomers(string prefixText, int count)
        {
            try
            {
                var result = _mediator.Send(new BookingRegisterSearchCustomersQuery
                {
                    prefixText = prefixText,
                    count = count
                }).Result;

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("SearchBranch")]
        public IActionResult SearchBranch(string prefixText, int count)
        {
            try
            {
                var result = _mediator.Send(new SearchBranchQuery
                {
                    prefixText = prefixText,
                    count = count
                }).Result;

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetSubtypeList")]
        public IActionResult GetSubtypeList(string selectionText)
        {
            try
            {
                var result = _mediator.Send(new GetSubtypeListQuery
                {
                    selectionText = selectionText
                }).Result;

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetBookingRegister")]
        public IActionResult GetBookingRegister(
            string fromDate,
            string toDate,
            string selectionColumn,
            string? selectionValue,
            string reportType)
        {
            try
            {
                var result = _mediator.Send(new GetBookingRegisterQuery
                {
                    fromDate = fromDate,
                    toDate = toDate,
                    selectionColumn = selectionColumn,
                    selectionValue = selectionValue ?? string.Empty,
                    reportType = reportType
                }).Result;

                if (reportType == "EXCEL")
                {
                    var csv = new StringBuilder();

                    foreach (DataColumn dc in result.Columns)
                    {
                        csv.Append(dc.ColumnName.Replace(",", "") + ",");
                    }

                    csv.AppendLine();

                    foreach (DataRow dr in result.Rows)
                    {
                        foreach (DataColumn dc in result.Columns)
                        {
                            csv.Append(dr[dc].ToString().Replace(",", "") + ",");
                        }
                        csv.AppendLine();
                    }

                    return File(
                        Encoding.UTF8.GetBytes(csv.ToString()),
                        "text/csv",
                        "BookingRegister.csv");
                }

                // SHOW
                var list = new List<Dictionary<string, object>>();

                foreach (DataRow row in result.Rows)
                {
                    var dict = new Dictionary<string, object>();

                    foreach (DataColumn col in result.Columns)
                    {
                        dict[col.ColumnName] = row[col];
                    }

                    list.Add(dict);
                }

                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }




    }
}
