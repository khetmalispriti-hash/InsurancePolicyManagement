using System;
using System.Threading.Tasks;
using Insurance.Application.DTOs;
using Insurance.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Insurance.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PoliciesController : ControllerBase
    {
        private readonly IPolicyService _service;
        public PoliciesController(IPolicyService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetPoliciesAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var p = await _service.GetPolicyAsync(id);
            if (p == null) return NotFound();
            return Ok(p);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PolicyDto dto)
        {
            var created = await _service.CreatePolicyAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] PolicyDto dto)
        {
            if (id != dto.Id) return BadRequest();
            var updated = await _service.UpdatePolicyAsync(dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var ok = await _service.DeletePolicyAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}
