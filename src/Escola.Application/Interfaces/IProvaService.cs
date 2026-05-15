using Escola.Common.DTOs.Provas;
using Escola.Common.Responses;

namespace Escola.Application.Interfaces;

public interface IProvaService
{
    Task<ApiResponse<ProvaDto>> CriarAsync(CriarProvaDto dto);
    Task<ApiResponse<List<ProvaDto>>> ListarAsync(int? escolaId = null);
}
