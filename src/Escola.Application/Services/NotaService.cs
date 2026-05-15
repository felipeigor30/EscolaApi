using Escola.Application.Interfaces;
using Escola.Common.DTOs.Notas;
using Escola.Common.Responses;
using Escola.Domain.Entities;

namespace Escola.Application.Services;

public class NotaService : INotaService
{
    private readonly IUnitOfWork _uow;

    public NotaService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<ApiResponse<NotaDto>> LancarAsync(LancarNotaDto dto)
    {
        var aluno = await _uow.Alunos.ObterPorIdAsync(dto.AlunoId);
        if (aluno is null)
            return ApiResponse<NotaDto>.Fail("Aluno não encontrado.");

        var prova = await _uow.Provas.ObterPorIdAsync(dto.ProvaId);
        if (prova is null)
            return ApiResponse<NotaDto>.Fail("Prova não encontrada.");

        if (aluno.EscolaId != prova.EscolaId)
            return ApiResponse<NotaDto>.Fail("A prova e o aluno pertencem a escolas diferentes.");

        if (dto.ValorObtido < 0 || dto.ValorObtido > prova.ValorTotal)
            return ApiResponse<NotaDto>.Fail("A nota deve estar entre zero e o valor total da prova.");

        var notaExistente = (await _uow.Notas.BuscarAsync(x => x.AlunoId == dto.AlunoId && x.ProvaId == dto.ProvaId)).FirstOrDefault();
        if (notaExistente is not null)
        {
            notaExistente.ValorObtido = dto.ValorObtido;
            notaExistente.Observacao = dto.Observacao;
            _uow.Notas.Atualizar(notaExistente);
            await _uow.CommitAsync();
            notaExistente.Aluno = aluno;
            notaExistente.Prova = prova;
            return ApiResponse<NotaDto>.Ok(ToDto(notaExistente), "Nota atualizada com sucesso.");
        }

        var nota = new Nota
        {
            AlunoId = dto.AlunoId,
            ProvaId = dto.ProvaId,
            ValorObtido = dto.ValorObtido,
            Observacao = dto.Observacao
        };

        await _uow.Notas.AdicionarAsync(nota);
        await _uow.CommitAsync();

        nota.Aluno = aluno;
        nota.Prova = prova;
        return ApiResponse<NotaDto>.Ok(ToDto(nota), "Nota lançada com sucesso.");
    }

    public async Task<ApiResponse<List<NotaDto>>> ListarPorAlunoAsync(int alunoId)
    {
        var aluno = await _uow.Alunos.ObterPorIdAsync(alunoId);
        if (aluno is null)
            return ApiResponse<List<NotaDto>>.Fail("Aluno não encontrado.");

        var notas = await _uow.Notas.BuscarAsync(x => x.AlunoId == alunoId);
        var provas = await _uow.Provas.ListarAsync();

        var result = notas.Select(nota =>
        {
            var prova = provas.First(x => x.Id == nota.ProvaId);
            nota.Aluno = aluno;
            nota.Prova = prova;
            return ToDto(nota);
        }).ToList();

        return ApiResponse<List<NotaDto>>.Ok(result);
    }

    private static NotaDto ToDto(Nota nota) =>
        new(nota.Id, nota.AlunoId, nota.ProvaId, nota.Aluno.Nome, nota.Prova.Titulo, nota.Prova.Disciplina, nota.ValorObtido, nota.Prova.ValorTotal);
}
