using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TS.Result;

namespace eAppointmentServer.Application.Features.Patients.DeletePatientById
{
    public sealed record DeletePatientByIdCommand(Guid Id) : IRequest<Result<string>>;
}
