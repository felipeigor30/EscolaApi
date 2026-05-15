using Escola.Application.Interfaces;
using Escola.Common.DTOs.Presencas;
using Escola.Common.Responses;
using Escola.Domain.Entities;

namespace Escola.Application.Services;

public class PresencaService : IPresencaService
{
    private readonly IUnitOfWork _uow;

    public PresencaService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<ApiResponse<PresencaDto>> RegistrarAsync(RegistrarPresencaDto dto)
    {
        var aluno = await _uow.Alunos.ObterPorIdAsync(dto.AlunoId);
        if (aluno is null)
            return ApiResponse<PresencaDto>.Fail("Aluno não encontrado.");

        var data = dto.DataAula.Date;
        var presencaExistente = (await _uow.Presencas.BuscarAsync(x => x.AlunoId == dto.AlunoId && x.DataAula == data)).FirstOrDefault();
        if (presencaExistente is not null)
        {
            presencaExistente.Presente = dto.Presente;
            presencaExistente.Observacao = dto.Observacao;
            _uow.Presencas.Atualizar(presencaExistente);
            await _uow.CommitAsync();
            presencaExistente.Aluno = aluno;
            return ApiResponse<PresencaDto>.Ok(ToDto(presencaExistente), "Presença atualizada com sucesso.");
        }

        var presenca = new Presenca
        {
            AlunoId = dto.AlunoId,
            DataAula = data,
            Presente = dto.Presente,
            Observacao = dto.Observacao
        };

        await _uow.Presencas.AdicionarAsync(presenca);
        await _uow.CommitAsync();

        presenca.Aluno = aluno;
        return ApiResponse<PresencaDto>.Ok(ToDto(presenca), "Presença registrada com sucesso.");
    }

    public async Task<ApiResponse<List<PresencaDto>>> ListarPorAlunoAsync(int alunoId)
    {
        var aluno = await _uow.Alunos.ObterPorIdAsync(alunoId);
        if (aluno is null)
            return ApiResponse<List<PresencaDto>>.Fail("Aluno não encontrado.");

        var presencas = await _uow.Presencas.BuscarAsync(x => x.AlunoId == alunoId);
        foreach (var presenca in presencas)
            presenca.Aluno = aluno;

        return ApiResponse<List<PresencaDto>>.Ok(presencas.OrderByDescending(x => x.DataAula).Select(ToDto).ToList());
    }

    private static PresencaDto ToDto(Presenca presenca) =>
        new(presenca.Id, presenca.AlunoId, presenca.Aluno.Nome, presenca.DataAula, presenca.Presente, presenca.Observacao);
}
