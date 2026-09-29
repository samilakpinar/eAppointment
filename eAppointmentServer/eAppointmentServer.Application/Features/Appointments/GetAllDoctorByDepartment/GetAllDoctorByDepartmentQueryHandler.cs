using eAppointmentServer.Domain.Entities;
using eAppointmentServer.Domain.Enums;
using eAppointmentServer.Domain.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace eAppointmentServer.Application.Features.Appointments.GetAllDoctorByDepartment
{
    internal sealed class GetAllDoctorByDepartmentQueryHandler(
        IDoctorRepository doctorRepository) : IRequestHandler<GetAllDoctorByDepartmentQuery, Result<List<Doctor>>>
    {
        public async Task<Result<List<Doctor>>> Handle(GetAllDoctorByDepartmentQuery request, CancellationToken cancellationToken)
        {
            DepartmentEnum department = DepartmentEnum.FromValue(request.DepartmentValue);

            List<Doctor> doctors = await doctorRepository
                .GetAll()
                .Where(d => d.Department == department)
                .OrderBy(d => d.FirstName)
                .ToListAsync(cancellationToken);

            return doctors;
        }
    }
}
