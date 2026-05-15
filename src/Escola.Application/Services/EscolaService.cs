using Escola.Application.Interfaces;
using Escola.Common.DTOs.Escolas;
using Escola.Common.Responses;
using Escola.Domain.Entities;

namespace Escola.Application.Services;

public class EscolaService : IEscolaService
{
    private readonly IUnitOfWork _uow;

    public EscolaService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<ApiResponse<EscolaDto>> CriarAsync(CriarEscolaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
            return ApiResponse<EscolaDto>.Fail("O nome da escola é obrigatório.");

        var escola = new EscolaEntity
        {
            Nome = dto.Nome.Trim(),
            Cnpj = dto.Cnpj,
            Cidade = dto.Cidade
        };

        await _uow.Escolas.AdicionarAsync(escola);
        await _uow.CommitAsync();

        return ApiResponse<EscolaDto>.Ok(new EscolaDto(escola.Id, escola.Nome, escola.Cnpj, escola.Cidade));
    }

    public async Task<ApiResponse<List<EscolaDto>>> ListarAsync()
    {
        var escolas = await _uow.Escolas.ListarAsync();
        var result = escolas
            .OrderBy(x => x.Nome)
            .Select(x => new EscolaDto(x.Id, x.Nome, x.Cnpj, x.Cidade))
            .ToList();

        return ApiResponse<List<EscolaDto>>.Ok(result);
    }
}
