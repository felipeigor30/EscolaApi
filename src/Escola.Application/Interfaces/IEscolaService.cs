using Escola.Common.DTOs.Escolas;
using Escola.Common.Responses;

namespace Escola.Application.Interfaces;

public interface IEscolaService
{
    Task<ApiResponse<EscolaDto>> CriarAsync(CriarEscolaDto dto);
    Task<ApiResponse<List<EscolaDto>>> ListarAsync();
}
