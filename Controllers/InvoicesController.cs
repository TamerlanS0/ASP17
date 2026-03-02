using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.DTOs;
using Project.Entities;
using Project.Services;

namespace Project.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly TaskStatusChangeRequirement _requirement;

    public InvoicesController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
        _requirement = new TaskStatusChangeRequirement(context);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] QueryParameters param)
    {
        var query = _context.Invoices.Include(i => i.Rows).AsQueryable();

        var invoices = await query
            .Skip((param.PageNumber - 1) * param.PageSize)
            .Take(param.PageSize)
            .ToListAsync();

        return Ok(_mapper.Map<List<InvoiceResponseDto>>(invoices));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateInvoiceDto dto)
    {
        var invoice = _mapper.Map<Invoice>(dto);

        invoice.Rows.ForEach(r => r.Sum = r.Quantity * r.Amount);
        invoice.TotalSum = invoice.Rows.Sum(r => r.Sum);

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        return Ok(_mapper.Map<InvoiceResponseDto>(invoice));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Edit(Guid id, CreateInvoiceDto dto)
    {
        var invoice = await _context.Invoices.Include(i => i.Rows).FirstOrDefaultAsync(x => x.Id == id);
        if (invoice == null) return NotFound();

        if (invoice.Status != InvoiceStatus.Created)
            return BadRequest("Yalniz 'Created' olan invoice-lar edit ola biler");

        _context.InvoiceRows.RemoveRange(invoice.Rows);
        _mapper.Map(dto, invoice);

        invoice.Rows.ForEach(r => r.Sum = r.Quantity * r.Amount);
        invoice.TotalSum = invoice.Rows.Sum(r => r.Sum);
        invoice.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(_mapper.Map<InvoiceResponseDto>(invoice));
    }
}