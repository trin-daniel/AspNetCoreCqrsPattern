using System.Text.Json;
using AspNetCoreCqrsPattern.Application.Commands;
using AspNetCoreCqrsPattern.Application.DTOs.Output;
using AspNetCoreCqrsPattern.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreCqrsPattern.WebApi.Controllers;

[ApiController]
[Route("api/v1/members")]
public class MemberController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MemberOutputDTO>> GetMember(Guid id)
    {
        var query = new GetMemberByIdQuery(id);
        var response = await mediator.Send(query);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MemberOutputDTO>>> GetMembers([FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = new GetMembersPagedQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        var response = await mediator.Send(query);
        Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(response.Pagination));
        return Ok(response.Items);
    }

    [HttpPost]
    public async Task<ActionResult<MemberOutputDTO>> CreateMember(CreateMemberCommand request)
    {
        var command = new CreateMemberCommand(
            request.FirstName,
            request.LastName,
            request.Gender,
            request.Email
        );
        var response = await mediator.Send(command);
        return CreatedAtAction(nameof(GetMember), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<MemberOutputDTO>> UpdateMember(Guid id, UpdateMemberCommand request)
    {
        if (id != request.MemberId)
        {
            return BadRequest();
        }

        var command = new UpdateMemberCommand(
            request.MemberId,
            request.FirstName,
            request.LastName,
            request.Gender,
            request.Email
        );
        var response = await mediator.Send(command);
        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteMember(Guid id)
    {
        var command = new DeleteMemberCommand(id);
        await mediator.Send(command);
        return NoContent();
    }
}