using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using api.Data;
using api.Models;

[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public StudentsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> Get()
    {
        return await _context.Students.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult> Post(Student student)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Put(int id, Student student)
    {
        var data = await _context.Students.FindAsync(id);
        if (data == null) return NotFound();

        data.FirstName = student.FirstName;
        data.LastName = student.LastName;
        data.Mobile = student.Mobile;
        data.Address = student.Address;

        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var data = await _context.Students.FindAsync(id);
        if (data == null) return NotFound();

        _context.Students.Remove(data);
        await _context.SaveChangesAsync();
        return Ok();
    }
}