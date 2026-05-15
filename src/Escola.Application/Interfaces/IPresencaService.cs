using Escola.Common.DTOs.Presencas;
using Escola.Common.Responses;

namespace Escola.Application.Interfaces;

public interface IPresencaService
{
    Task<ApiResponse<PresencaDto>> RegistrarAsync(RegistrarPresencaDto dto);
    Task<ApiResponse<List<PresencaDto>>> ListarPorAlunoAsync(int alunoId);
}
