using Escola.Application.Interfaces;
using Escola.Common.DTOs.Provas;
using Escola.Common.Responses;
using Escola.Domain.Entities;

namespace Escola.Application.Services;

public class ProvaService : IProvaService
{
    private readonly IUnitOfWork _uow;

    public ProvaService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<ApiResponse<ProvaDto>> CriarAsync(CriarProvaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Titulo))
            return ApiResponse<ProvaDto>.Fail("O título da prova é obrigatório.");

        if (dto.ValorTotal <= 0)
            return ApiResponse<ProvaDto>.Fail("O valor total da prova deve ser maior que zero.");

        var escola = await _uow.Escolas.ObterPorIdAsync(dto.EscolaId);
        if (escola is null)
            return ApiResponse<ProvaDto>.Fail("Escola não encontrada.");

        var prova = new Prova
        {
            EscolaId = dto.EscolaId,
            Titulo = dto.Titulo.Trim(),
            Disciplina = dto.Disciplina.Trim(),
            DataProva = dto.DataProva,
            ValorTotal = dto.ValorTotal
        };

        await _uow.Provas.AdicionarAsync(prova);
        await _uow.CommitAsync();

        return ApiResponse<ProvaDto>.Ok(ToDto(prova));
    }

    public async Task<ApiResponse<List<ProvaDto>>> ListarAsync(int? escolaId = null)
    {
        var provas = escolaId.HasValue
            ? await _uow.Provas.BuscarAsync(x => x.EscolaId == escolaId.Value)
            : await _uow.Provas.ListarAsync();

        return ApiResponse<List<ProvaDto>>.Ok(provas.OrderByDescending(x => x.DataProva).Select(ToDto).ToList());
    }

    private static ProvaDto ToDto(Prova prova) =>
        new(prova.Id, prova.EscolaId, prova.Titulo, prova.Disciplina, prova.DataProva, prova.ValorTotal);
}
