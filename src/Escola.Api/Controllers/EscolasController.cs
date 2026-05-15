using Escola.Application.Interfaces;
using Escola.Common.DTOs.Escolas;
using Microsoft.AspNetCore.Mvc;

namespace Escola.Api.Controllers;

[ApiController]
[Route("api/escolas")]
public class EscolasController : ControllerBase
{
    private readonly IEscolaService _service;

    public EscolasController(IEscolaService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Criar(CriarEscolaDto dto)
    {
        var response = await _service.CriarAsync(dto);
        return response.Sucesso ? Created("", response) : BadRequest(response);
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var response = await _service.ListarAsync();
        return Ok(response);
    }
}
