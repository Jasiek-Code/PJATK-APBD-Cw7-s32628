using System.ComponentModel.DataAnnotations;

namespace cw7_entityframework.DTOs;

public record UpdatePcRequest(
    [MaxLength(50)] string Name,
    float Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock
);