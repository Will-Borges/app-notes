using App.Notes.Application.DTOs;
using App.Notes.Application.UseCases.Notes.Base.Create;
using App.Notes.Application.UseCases.Notes.Base.Delete;
using App.Notes.Application.UseCases.Notes.Base.Search;
using App.Notes.Application.UseCases.Notes.Base.Update;
using App.Notes.Application.UseCases.Notes.SearchListNotes;
using App.Notes.Application.UseCases.Notes.ToggleFavorite;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace App.Notes.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/notes")]
public class NotesController(
    ICreateNote createNote,
    IDeleteNote deleteNote,
    ISearchNote searchNote,
    IUpdateNote updateNote,
    IListNotes listNotes,
    IToggleFavorite toggleFavorite
    ) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NoteDto>>> List(string? search, bool? favorite, CancellationToken ct)
    {
        try
        {
            return Ok(await listNotes.Execute(search, favorite, ct));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<NoteDto>> Get(Guid id, CancellationToken ct)
    {
        try
        {
            var response = await searchNote.Execute(id, ct);
            return response is null ? StatusCode(400, "Not found") : Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateNoteBody body, CancellationToken ct)
    {
        try
        {
            var id = await createNote.Execute(body.Title, body.Content, ct);
            return CreatedAtAction(nameof(Get), new { id }, id);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    public record CreateNoteBody(string Title, string? Content);

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateNoteBody body, CancellationToken ct)
    {
        try
        {
            var ok = await updateNote.Execute(id, body.Title, body.Content, ct);
            return ok ? Ok("Update with success.") : NotFound("Not found.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    public record UpdateNoteBody(string Title, string? Content);

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try
        {
            var ok = await deleteNote.Execute(id, ct);
            return ok ? Ok("Deleted with success.") : NotFound();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost("{id:guid}/favorite")]
    public async Task<IActionResult> ToggleFavorite(Guid id, CancellationToken ct)
    {
        try
        {
            var ok = await toggleFavorite.Execute(id, ct);
            return ok ? Ok("Favorited with success.") : NotFound();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
