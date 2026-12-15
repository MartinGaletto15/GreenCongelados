using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Requests.Update;

public record UpdateCartItemRequest(
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")] int Quantity
);