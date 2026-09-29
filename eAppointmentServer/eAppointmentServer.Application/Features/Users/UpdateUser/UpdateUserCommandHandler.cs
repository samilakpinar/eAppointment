using AutoMapper;
using eAppointmentServer.Domain.Entities;
using eAppointmentServer.Domain.Repositories;
using GenericRepository;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace eAppointmentServer.Application.Features.Users.UpdateUser
{
    internal sealed class UpdateUserCommandHandler(
        UserManager<AppUser> userManager,
        IUserRoleRepository userRoleRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper) : IRequestHandler<UpdateUserCommand, Result<string>>
    {
        public async Task<Result<string>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            AppUser? user = await userManager.FindByIdAsync(request.Id.ToString());
            if (user is null)
            {
                return Result<string>.Failure("Kullanıcı bulunamadı");
            }

            if (user.Email != request.Email)
            {
                if (await userManager.Users.AnyAsync(p => p.Email == request.Email, cancellationToken))
                {
                    return Result<string>.Failure("Bu e-posta adresi kullanılıyor");
                }
            }

            if (user.UserName != request.UserName)
            {
                if (await userManager.Users.AnyAsync(p => p.UserName == request.UserName, cancellationToken))
                {
                    return Result<string>.Failure("Bu kullanıcı adı kullanılıyor");
                }
            }

            mapper.Map(request, user);
            IdentityResult result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return Result<string>.Failure(result.Errors.Select(s => s.Description).ToList());
            }

            if (request.RoleIds.Any())
            {
                List<AppUserRole> currentUserRoles = await userRoleRepository.GetAll().Where(p => p.UserId == user.Id).ToListAsync(cancellationToken);
                userRoleRepository.DeleteRange(currentUserRoles);
                await unitOfWork.SaveChangesAsync(cancellationToken);

                List<AppUserRole> newUserRoles = request.RoleIds
                    .Select(roleId => new AppUserRole { RoleId = roleId, UserId = user.Id })
                    .ToList();

                await userRoleRepository.AddRangeAsync(newUserRoles, cancellationToken);
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }

            return "Kullanıcı güncelleme başarılı";
        }
    }
}
