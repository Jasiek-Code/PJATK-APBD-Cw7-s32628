using cw7_entityframework.Models;

namespace cw7_entityframework.DTOs;

public record ComponentResponse(
    string Code,
    string Name,
    string Description,
    ManufacturerResponse Manufacturer,
    TypeResponse Type
    );