using Escola.Application.Interfaces;
using Escola.Common.DTOs.Alunos;
using Escola.Common.Responses;
using Escola.Domain.Entities;

namespace Escola.Application.Services;

public class AlunoService : IAlunoService
{
    private readonly IUnitOfWork _uow;

    public AlunoService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<ApiResponse<AlunoDto>> CriarAsync(CriarAlunoDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
            return ApiResponse<AlunoDto>.Fail("O nome do aluno é obrigatório.");

        var escola = await _uow.Escolas.ObterPorIdAsync(dto.EscolaId);
        if (escola is null)
            return ApiResponse<AlunoDto>.Fail("Escola não encontrada.");

        var aluno = new Aluno
        {
            EscolaId = dto.EscolaId,
            Nome = dto.Nome.Trim(),
            Email = dto.Email,
            DataNascimento = dto.DataNascimento
        };

        await _uow.Alunos.AdicionarAsync(aluno);
        await _uow.CommitAsync();

        return ApiResponse<AlunoDto>.Ok(ToDto(aluno));
    }

    public async Task<ApiResponse<List<AlunoDto>>> ListarAsync(int? escolaId = null)
    {
        var alunos = escolaId.HasValue
            ? await _uow.Alunos.BuscarAsync(x => x.EscolaId == escolaId.Value)
            : await _uow.Alunos.ListarAsync();

        return ApiResponse<List<AlunoDto>>.Ok(alunos.OrderBy(x => x.Nome).Select(ToDto).ToList());
    }

    public async Task<ApiResponse<AlunoDto>> AtualizarAsync(int id, AtualizarAlunoDto dto)
    {
        var aluno = await _uow.Alunos.ObterPorIdAsync(id);
        if (aluno is null)
            return ApiResponse<AlunoDto>.Fail("Aluno não encontrado.");

        aluno.Nome = dto.Nome.Trim();
        aluno.Email = dto.Email;
        aluno.DataNascimento = dto.DataNascimento;

        _uow.Alunos.Atualizar(aluno);
        await _uow.CommitAsync();

        return ApiResponse<AlunoDto>.Ok(ToDto(aluno));
    }

    public async Task<ApiResponse<bool>> RemoverAsync(int id)
    {
        var aluno = await _uow.Alunos.ObterPorIdAsync(id);
        if (aluno is null)
            return ApiResponse<bool>.Fail("Aluno não encontrado.");

        _uow.Alunos.Remover(aluno);
        await _uow.CommitAsync();

        return ApiResponse<bool>.Ok(true, "Aluno removido com sucesso.");
    }

    private static AlunoDto ToDto(Aluno aluno) =>
        new(aluno.Id, aluno.EscolaId, aluno.Nome, aluno.Email, aluno.DataNascimento);
}
