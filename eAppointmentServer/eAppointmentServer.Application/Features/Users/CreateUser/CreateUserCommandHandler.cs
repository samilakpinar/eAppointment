using AutoMapper;
using eAppointmentServer.Domain.Entities;
using eAppointmentServer.Domain.Repositories;
using GenericRepository;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace eAppointmentServer.Application.Features.Users.CreateUser
{
    internal sealed class CreateUserCommandHandler(
        UserManager<AppUser> userManager,
        IUserRoleRepository userRoleRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper) : IRequestHandler<CreateUserCommand, Result<string>>
    {
        public async Task<Result<string>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            if (await userManager.Users.AnyAsync(p => p.Email == request.Email, cancellationToken))
            {
                return Result<string>.Failure("Bu e-posta adresi kullanılıyor");
            }

            if (await userManager.Users.AnyAsync(p => p.UserName == request.UserName, cancellationToken))
            {
                return Result<string>.Failure("Bu kullanıcı adı kullanılıyor");
            }

            AppUser user = mapper.Map<AppUser>(request);
            IdentityResult result = await userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                return Result<string>.Failure(result.Errors.Select(s => s.Description).ToList());
            }

            if (request.RoleIds.Any())
            {
                List<AppUserRole> userRoles = request.RoleIds
                    .Select(roleId => new AppUserRole { RoleId = roleId, UserId = user.Id })
                    .ToList();

                await userRoleRepository.AddRangeAsync(userRoles, cancellationToken);
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }

            return "Kullanıcı başarıyla oluşturuldu";
        }
    }
}
