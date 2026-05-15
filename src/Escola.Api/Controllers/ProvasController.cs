using Escola.Application.Interfaces;
using Escola.Common.DTOs.Provas;
using Microsoft.AspNetCore.Mvc;

namespace Escola.Api.Controllers;

[ApiController]
[Route("api/provas")]
public class ProvasController : ControllerBase
{
    private readonly IProvaService _service;

    public ProvasController(IProvaService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Criar(CriarProvaDto dto)
    {
        var response = await _service.CriarAsync(dto);
        return response.Sucesso ? Created("", response) : BadRequest(response);
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int? escolaId)
    {
        var response = await _service.ListarAsync(escolaId);
        return Ok(response);
    }
}
