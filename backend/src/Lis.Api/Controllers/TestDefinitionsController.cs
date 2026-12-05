using Lis.Application.DTOs;
using Lis.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestDefinitionsController : ControllerBase
{
    private readonly ITestDefinitionService _service;

    public TestDefinitionsController(ITestDefinitionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TestDefinitionDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TestDefinitionDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var test = await _service.GetByIdAsync(id, cancellationToken);
        return test is null ? NotFound() : Ok(test);
    }
}