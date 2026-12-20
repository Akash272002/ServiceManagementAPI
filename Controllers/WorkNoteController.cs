using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceManagementAPI.DTOs.WorkNote;
using ServiceManagementAPI.Interfaces;
using System.Security.Claims;

namespace ServiceManagementAPI.Controllers
{
    [ApiController]
    [Route("api/v1/Work-Order")]
    [Authorize]
    public class WorkNoteController:ControllerBase
    {

        private readonly IWorkNoteService _WrokNoteService;

        public WorkNoteController(IWorkNoteService wrokNoteService)
        {
           _WrokNoteService = wrokNoteService;
        }

        [HttpPost("{id}/notes")]
        [Authorize(Roles ="Admin, Staff, Employee")]
        public async Task<ActionResult<WorkNoteResponseDTO>> AddWorkNote(int id, [FromForm] WorkNoteRequestDTO request)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await _WrokNoteService.AddWorkNoteAsync(id, request, userId);

            return Ok(result);
        }

        [HttpGet("{id}/notes")]
        [Authorize(Roles = "Admin, Staff, Employee")]
        public async Task<ActionResult<List<WorkNoteResponseDTO>>> GetWorkNotesAsync(int id)
        {
           

            var result = await _WrokNoteService.GetWorkNotesAsync(id);

            return Ok(result);
        }

    }
}
