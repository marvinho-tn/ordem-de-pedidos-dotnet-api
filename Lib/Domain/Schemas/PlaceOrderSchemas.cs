namespace Lib.Domain.Schemas;

public record PlaceOrderInput(string? UserId, float? TotalAmount);
public record PlaceOrderOutput(string Id);