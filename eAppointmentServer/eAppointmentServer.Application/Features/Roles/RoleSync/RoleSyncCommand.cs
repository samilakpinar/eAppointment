using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TS.Result;

namespace eAppointmentServer.Application.Features.Roles.RoleSync
{
    public sealed record RoleSyncCommand() : IRequest<Result<string>>;
}
