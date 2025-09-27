namespace App.Notes.Application.DTOs;

public record NoteDto(
    Guid Id,
    string Title,
    string? Content,
    bool Favorite, 
    DateTime UpdatedAt);
