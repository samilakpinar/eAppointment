using eAppointmentServer.Domain.Entities;
using eAppointmentServer.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace eAppointmentServer.Application.Features.Appointments.GetAllAppointmentsByDoctorId
{
    internal sealed class GetAllAppointmentsByDoctorIdQueryHandler(
        IAppointmentRepository appointmentRepository) : IRequestHandler<GetAllAppointmentsByDoctorIdQuery, Result<List<GetAllAppointmentsByDoctorIdQueryResponse>>>
    {
        public async Task<Result<List<GetAllAppointmentsByDoctorIdQueryResponse>>> Handle(GetAllAppointmentsByDoctorIdQuery request, CancellationToken cancellationToken)
        {
            List<Appointment> appointments = await appointmentRepository
                .GetAll()
                .Include(a => a.Patient)
                .Where(a => a.DoctorId == request.DoctorId)
                .ToListAsync(cancellationToken);

            List<GetAllAppointmentsByDoctorIdQueryResponse> response = appointments
                .Select(a => new GetAllAppointmentsByDoctorIdQueryResponse(
                    a.Id,
                    a.StartDate,
                    a.EndDate,
                    a.Patient!.FullName,
                    a.Patient))
                .ToList();

            return response;
        }
    }
}
