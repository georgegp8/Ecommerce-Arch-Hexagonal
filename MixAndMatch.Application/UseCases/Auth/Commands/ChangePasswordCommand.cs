using System.Text.Json.Serialization;
using MediatR;
using MixAndMatch.Application.Common;
using MixAndMatch.Domain.Ports.IRepositories;
using MixAndMatch.Domain.Ports.IServices;

namespace MixAndMatch.Application.UseCases.Auth.Commands;

public class ChangePasswordCommand : IRequest<ApiResponse<bool>>
{
    [JsonIgnore]
    public long UsuarioId { get; set; }

    public required string Codigo { get; set; }
    public required string ContraseniaNueva { get; set; }
}

public class ChangePasswordCommandHandler(IUnitOfWork _uow, IRedisCacheService _cache, IPasswordService _passwordService)
    : IRequestHandler<ChangePasswordCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _uow.Usuarios.GetById(request.UsuarioId);

        if (usuario is null)
            return ApiResponse<bool>.Fail("Usuario no encontrado.", ErrorType.NotFound);

        if (string.IsNullOrEmpty(usuario.Contrasenia))
            return ApiResponse<bool>.Fail(
                "Tu cuenta inicia sesión con Google y no tiene contraseña local.", ErrorType.Validation);

        var key = $"otp:cambio-password:{request.UsuarioId}";
        var guardado = await _cache.GetAsync(key);

        if (guardado is null || guardado != request.Codigo)
            return ApiResponse<bool>.Fail("El código es inválido o ya expiró.", ErrorType.Validation);

        await _cache.DeleteAsync(key);

        usuario.Contrasenia = _passwordService.Hash(request.ContraseniaNueva);
        usuario.UpdatedAt   = DateTime.UtcNow;

        await _uow.Usuarios.Update(usuario);
        await _uow.Complete();

        return ApiResponse<bool>.Ok(true, "Contraseña actualizada correctamente.");
    }
}
