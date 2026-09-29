using eAppointmentServer.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TS.Result;

namespace eAppointmentServer.Application.Features.Patients.GetAllPatient
{
    public sealed record GetAllPatientQuery() : IRequest<Result<List<Patient>>>;
}
