using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todos los usuarios registrados.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<User>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        _logger.LogInformation("Obteniendo todos los usuarios");
        return Ok(_userService.GetAll());
    }

    /// <summary>
    /// Obtiene un usuario por su ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<User> GetById(Guid id)
    {
        _logger.LogInformation("Buscando usuario con ID: {Id}", id);
        var user = _userService.GetById(id);

        if (user is null)
        {
            _logger.LogWarning("Usuario con ID {Id} no encontrado", id);
            return NotFound(new { message = $"Usuario con ID {id} no encontrado" });
        }

        return Ok(user);
    }

    /// <summary>
    /// Crea un nuevo usuario.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(User), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<User> Create([FromBody] User user)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (_userService.EmailExists(user.Email))
        {
            _logger.LogWarning("Intento de registro con email duplicado: {Email}", user.Email);
            return Conflict(new { message = "El email ya está registrado" });
        }

        // Asegurar ID y fechas nuevas
        user.Id = Guid.NewGuid();
        user.CreatedAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;

        var created = _userService.Create(user);
        _logger.LogInformation("Usuario creado con ID: {Id}", created.Id);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Actualiza parcialmente un usuario existente.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<User> Update(Guid id, [FromBody] UpdateUserRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (request.Email is not null && _userService.EmailExists(request.Email, excludeId: id))
        {
            return Conflict(new { message = "El email ya está en uso por otro usuario" });
        }

        var updated = _userService.Update(id, request);
        if (updated is null)
        {
            _logger.LogWarning("Intento de actualizar usuario inexistente con ID: {Id}", id);
            return NotFound(new { message = $"Usuario con ID {id} no encontrado" });
        }

        _logger.LogInformation("Usuario con ID {Id} actualizado", id);
        return Ok(updated);
    }

    /// <summary>
    /// Elimina un usuario por su ID.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(Guid id)
    {
        var deleted = _userService.Delete(id);
        if (!deleted)
        {
            _logger.LogWarning("Intento de eliminar usuario inexistente con ID: {Id}", id);
            return NotFound(new { message = $"Usuario con ID {id} no encontrado" });
        }

        _logger.LogInformation("Usuario con ID {Id} eliminado", id);
        return NoContent();
    }
}
