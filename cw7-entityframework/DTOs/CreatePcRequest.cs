using System.ComponentModel.DataAnnotations;

namespace cw7_entityframework.DTOs;

public record CreatePcRequest(
    [MaxLength(50)] string Name,
    float Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock
);