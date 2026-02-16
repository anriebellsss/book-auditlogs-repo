using Books.Application.Commands;
using Books.Application.Dtos;
using Books.Application.Enums;
using Books.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Books.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BookController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(BookCreatedResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] BookCreateDto dto,
        CancellationToken cancellationToken)
    {
        var command = new CreateBookCommand(dto.Title, dto.Description, dto.PublishedDate, dto.AuthorNames);
        var commandResponse = await mediator.Send(command, cancellationToken);

        if (commandResponse.ResponseEnum == CommandResponseEnum.Duplicate)
        {
            return Conflict(new
            {
                message = $"Book with the title {dto.Title} already exists."
            });
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = commandResponse.BookId },
            new BookCreatedResponseDto(commandResponse.BookId));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] BookUpdateDto dto,
        CancellationToken cancellationToken)
    {
        var command = new UpdateBookCommand(id, dto.Title, dto.Description, dto.PublishedDate, dto.AuthorNames);
        var commandResponse = await mediator.Send(command, cancellationToken);

        if (commandResponse.ResponseEnum == CommandResponseEnum.NotFound)
        {
            return NotFound(new
            {
                message = $"Book with the title {dto.Title} does not exist."
            });
        }

        if (commandResponse.ResponseEnum == CommandResponseEnum.Duplicate)
        {
            return Conflict(new
            {
                message = $"Book with the title {dto.Title} already exists."
            });
        }

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await mediator.Send(new DeleteBookCommand(id), cancellationToken);

        if (!deleted)
        {
            return NotFound(new 
            { 
                Message = $"Book with id {id} not found." 
            });
        }

        return NoContent();
    }

    [HttpGet()]
    [ProducesResponseType(typeof(IReadOnlyCollection<BookDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<BookDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBooksQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpPost("auditlogs")]
    [ProducesResponseType(typeof(IReadOnlyCollection<BookDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<BookDto>>> GetAll(
        [FromBody] BookAuditLogQueryDto dto,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new GetBookAuditLogsQuery(
                dto.Filters,
                dto.SortBy,
                dto.Ascending,
                dto.Page,
                dto.PageSize)
            , cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(IReadOnlyCollection<BookDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<BookDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBookQuery(id), cancellationToken);

        if (result is null)
        {
            return NotFound(new { Message = $"Book with id {id} not found." });
        }

        return Ok(result);
    }

}
