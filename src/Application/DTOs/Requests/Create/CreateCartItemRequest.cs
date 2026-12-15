using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Requests.Create;

public record CreateCartItemRequest(
    [Required(ErrorMessage = "El producto es obligatorio.")] int IdProduct,
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")] int Quantity
);