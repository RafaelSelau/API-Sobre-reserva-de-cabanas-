namespace ApiCabanas.Dtos;

/// <summary>
/// DTO de entrada para criar ou atualizar uma cabana.
/// O campo Id não está presente — é gerado automaticamente pelo banco.
/// </summary>
public record CabanaInputDto(
    string Nome,
    string Localizacao,
    decimal PrecoPorNoite,
    int CapacidadeHospedes,
    bool Disponivel
);
