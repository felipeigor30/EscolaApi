using Escola.Application.Interfaces;
using Escola.Common.DTOs.Notas;
using Microsoft.AspNetCore.Mvc;

namespace Escola.Api.Controllers;

[ApiController]
[Route("api/notas")]
public class NotasController : ControllerBase
{
    private readonly INotaService _service;

    public NotasController(INotaService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Lancar(LancarNotaDto dto)
    {
        var response = await _service.LancarAsync(dto);
        return response.Sucesso ? Ok(response) : BadRequest(response);
    }

    [HttpGet("aluno/{alunoId:int}")]
    public async Task<IActionResult> ListarPorAluno(int alunoId)
    {
        var response = await _service.ListarPorAlunoAsync(alunoId);
        return response.Sucesso ? Ok(response) : NotFound(response);
    }
}
