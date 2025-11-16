namespace Lib.Domain.Models;

public record Order(
    Guid Id, 
    Guid UserId, 
    float TotalAmount, 
    DateTime CreatedAt);