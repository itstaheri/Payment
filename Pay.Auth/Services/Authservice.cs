using AuthService.Grpc;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using Pay.Auth.Database;
using Pay.Auth.Entities;

namespace Pay.Auth.Services;

public class AuthService : AuthGrpc.AuthGrpcBase
{
    private readonly AuthDBContext _context;

    public AuthService(AuthDBContext context)
    {
        _context = context;
    }

    public  override async Task<AuthResponse> Login(LoginRequest request, ServerCallContext context)
    {
        
       
        var user= await _context.Users.FirstOrDefaultAsync(x => x.Username == request.Username);
        if(user!=null)
            return new AuthResponse
            {
                ExpiresAt = DateTime.Now.AddDays(1).ToLongDateString(),
                Token = Guid.CreateVersion7().ToString(),
                RefreshToken = Guid.CreateVersion7().ToString(),
            };
        else
        {
            return null;
        }
    }

    public override async Task<AuthResponse> Register(RegisterRequest request, ServerCallContext context)
    {
        await _context.Users.AddAsync(new User
        {
            Username = request.Username,
            Password = request.Password,
            Email = request.Email,
        });
        await _context.SaveChangesAsync();

        return new AuthResponse
        {
            ExpiresAt = DateTime.Now.AddDays(1).ToLongDateString(),
            Token = Guid.CreateVersion7().ToString(),
            RefreshToken = Guid.CreateVersion7().ToString(),
        };
        

    }
}