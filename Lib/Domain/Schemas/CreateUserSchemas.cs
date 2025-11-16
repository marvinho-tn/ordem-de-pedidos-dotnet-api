namespace Lib.Domain.Schemas;

public record CreateUserInput(string? Name, string? Email, string? Password);
public record CreateUserOutput(string Id);