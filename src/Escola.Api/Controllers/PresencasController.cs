using Escola.Application.Interfaces;
using Escola.Common.DTOs.Presencas;
using Microsoft.AspNetCore.Mvc;

namespace Escola.Api.Controllers;

[ApiController]
[Route("api/presencas")]
public class PresencasController : ControllerBase
{
    private readonly IPresencaService _service;

    public PresencasController(IPresencaService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Registrar(RegistrarPresencaDto dto)
    {
        var response = await _service.RegistrarAsync(dto);
        return response.Sucesso ? Ok(response) : BadRequest(response);
    }

    [HttpGet("aluno/{alunoId:int}")]
    public async Task<IActionResult> ListarPorAluno(int alunoId)
    {
        var response = await _service.ListarPorAlunoAsync(alunoId);
        return response.Sucesso ? Ok(response) : NotFound(response);
    }
}
