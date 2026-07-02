using System.Text.Json.Serialization;
using MediatR;
using MixAndMatch.Application.Common;
using MixAndMatch.Domain.Ports.IRepositories;
using MixAndMatch.Domain.Ports.IServices;

namespace MixAndMatch.Application.UseCases.Auth.Commands;

public class SolicitarOtpCambioPasswordCommand : IRequest<ApiResponse<bool>>
{
    [JsonIgnore]
    public long UsuarioId { get; set; }
}

public class SolicitarOtpCambioPasswordCommandHandler(
    IUnitOfWork _uow,
    IRedisCacheService _cache,
    IEmailService _emailService,
    IEmailTemplateService _templates)
    : IRequestHandler<SolicitarOtpCambioPasswordCommand, ApiResponse<bool>>
{
    private static readonly TimeSpan Expiracion = TimeSpan.FromMinutes(5);

    public async Task<ApiResponse<bool>> Handle(SolicitarOtpCambioPasswordCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _uow.Usuarios.GetById(request.UsuarioId);

        if (usuario is null)
            return ApiResponse<bool>.Fail("Usuario no encontrado.", ErrorType.NotFound);

        if (string.IsNullOrEmpty(usuario.Contrasenia))
            return ApiResponse<bool>.Fail(
                "Tu cuenta inicia sesión con Google y no tiene contraseña local.", ErrorType.Validation);

        var codigo = System.Security.Cryptography.RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        await _cache.SetAsync($"otp:cambio-password:{request.UsuarioId}", codigo, Expiracion);

        var html = _templates.Render("CambioContrasenia", new Dictionary<string, string>
        {
            ["NombreUsuario"] = usuario.NombreUsuario,
            ["Codigo"]        = codigo
        });

        await _emailService.SendAsync(usuario.Email, "Código de cambio de contraseña - Mix&Match", html);

        return ApiResponse<bool>.Ok(true, "Se envió el código de verificación a tu correo.");
    }
}
