using System;
using System.Data;
using ERP.Application.Queries.BrnConnectivityData;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrnConnectivityDataController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BrnConnectivityDataController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetZones")]
        public IActionResult GetZones(string branchType, string branch)
        {
            try
            {
                var result = _mediator.Send(new GetZonesQuery
                {
                    BranchType = branchType,
                    Branch = branch
                }).Result;

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetOriginBranchesByZone")]
        public IActionResult GetOriginBranchesByZone(string originZone)
        {
            try
            {
                var result = _mediator.Send(new GetOriginBranchesByZoneQuery
                {
                    OriginZone = originZone
                }).Result;

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetDestinationBranchesByZone")]
        public IActionResult GetDestinationBranchesByZone(string destinationZone)
        {
            try
            {
                var result = _mediator.Send(new GetDestinationBranchesByZoneQuery
                {
                    DestinationZone = destinationZone
                }).Result;

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("GetBrnConnectivityReport")]
        public IActionResult GetBrnConnectivityReport(
    [FromBody] GetBrnConnectivityReportQuery query)
        {
            try
            {
                var dt = _mediator.Send(query).Result;

                var list = new List<Dictionary<string, object>>();

                foreach (DataRow row in dt.Rows)
                {
                    var dict = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                        dict[col.ColumnName] = row[col];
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
