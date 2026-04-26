using Microsoft.AspNetCore.Mvc;
using DoLibrary.Application.DTOs;
using DoLibrary.Application.Services;

namespace DoLibrary.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MemberDto>>> GetAll()
    {
        var members = await _memberService.GetAllAsync();
        return Ok(members);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MemberDto>> GetById(Guid id)
    {
        var member = await _memberService.GetByIdAsync(id);
        if (member == null)
            return NotFound();

        return Ok(member);
    }

    [HttpGet("email/{email}")]
    public async Task<ActionResult<MemberDto>> GetByEmail(string email)
    {
        var member = await _memberService.GetByEmailAsync(email);
        if (member == null)
            return NotFound();

        return Ok(member);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<MemberDto>>> GetActive()
    {
        var members = await _memberService.GetActiveMembersAsync();
        return Ok(members);
    }

    [HttpPost]
    public async Task<ActionResult<MemberDto>> Create([FromBody] CreateMemberDto createMemberDto)
    {
        try
        {
            var member = await _memberService.CreateAsync(createMemberDto);
            return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<MemberDto>> Update(Guid id, [FromBody] UpdateMemberDto updateMemberDto)
    {
        try
        {
            var member = await _memberService.UpdateAsync(id, updateMemberDto);
            return Ok(member);
        }
        catch (Application.Exceptions.NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var result = await _memberService.DeleteAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpPost("{id}/deactivate")]
    public async Task<ActionResult> Deactivate(Guid id)
    {
        var result = await _memberService.DeactivateAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpPost("{id}/activate")]
    public async Task<ActionResult> Activate(Guid id)
    {
        var result = await _memberService.ActivateAsync(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
