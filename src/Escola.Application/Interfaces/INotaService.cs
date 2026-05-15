using Escola.Common.DTOs.Notas;
using Escola.Common.Responses;

namespace Escola.Application.Interfaces;

public interface INotaService
{
    Task<ApiResponse<NotaDto>> LancarAsync(LancarNotaDto dto);
    Task<ApiResponse<List<NotaDto>>> ListarPorAlunoAsync(int alunoId);
}
