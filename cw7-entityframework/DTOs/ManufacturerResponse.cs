namespace cw7_entityframework.DTOs;

public record ManufacturerResponse(
    int Id,
    string Abbreviation,
    string FullName,
    DateTime FoundationDate
);