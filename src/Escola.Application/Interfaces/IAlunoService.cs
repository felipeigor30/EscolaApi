using Escola.Common.DTOs.Alunos;
using Escola.Common.Responses;

namespace Escola.Application.Interfaces;

public interface IAlunoService
{
    Task<ApiResponse<AlunoDto>> CriarAsync(CriarAlunoDto dto);
    Task<ApiResponse<List<AlunoDto>>> ListarAsync(int? escolaId = null);
    Task<ApiResponse<AlunoDto>> AtualizarAsync(int id, AtualizarAlunoDto dto);
    Task<ApiResponse<bool>> RemoverAsync(int id);
}
