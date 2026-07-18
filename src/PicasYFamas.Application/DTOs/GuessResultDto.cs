namespace PicasYFamas.Application.DTOs;

public record GuessResultDto(int Picas, int Famas, string Message, bool IsFinished, string Status, string? SecretNumber);
