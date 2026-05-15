using Escola.Application.Interfaces;
using Escola.Common.DTOs.Alunos;
using Microsoft.AspNetCore.Mvc;

namespace Escola.Api.Controllers;

[ApiController]
[Route("api/alunos")]
public class AlunosController : ControllerBase
{
    private readonly IAlunoService _service;

    public AlunosController(IAlunoService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Criar(CriarAlunoDto dto)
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

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, AtualizarAlunoDto dto)
    {
        var response = await _service.AtualizarAsync(id, dto);
        return response.Sucesso ? Ok(response) : NotFound(response);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id)
    {
        var response = await _service.RemoverAsync(id);
        return response.Sucesso ? Ok(response) : NotFound(response);
    }
}
