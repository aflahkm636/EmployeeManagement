using AutoMapper;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Data;
using EmployeeManagement.models;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public EmployeeController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> GetEmployees()
        {
            var employees = await _context.Employees
                                .Include(e => e.Department)
                                .Include(e => e.Manager)
                                .ToListAsync();

            return Ok(_mapper.Map<List<EmployeeResponseDto>>(employees));
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeResponseDto>> GetEmployee(int id)
        {
            var employee = await _context.Employees
                                .Include(e => e.Department)
                                .Include(e => e.Manager)
                                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null) return NotFound();

            return Ok(_mapper.Map<EmployeeResponseDto>(employee));
        }

        
        [HttpPost]
        public async Task<ActionResult<EmployeeResponseDto>> CreateEmployee(EmployeeRequestDto request)
        {
            var employee = _mapper.Map<Employee>(request);

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var response = _mapper.Map<EmployeeResponseDto>(employee);
            return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, response);
        }

      
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, EmployeeRequestDto request)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            _mapper.Map(request, employee); 
            await _context.SaveChangesAsync();

            return NoContent();
        }

     
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
