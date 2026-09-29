using eAppointmentServer.Domain.Entities;
using eAppointmentServer.Domain.Repositories;
using GenericRepository;
using MediatR;
using System.Globalization;
using TS.Result;

namespace eAppointmentServer.Application.Features.Appointments.UpdateAppointment
{
    internal sealed class UpdateAppointmentCommandHandler(
        IAppointmentRepository appointmentRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<UpdateAppointmentCommand, Result<string>>
    {
        private const string DateFormat = "MM.dd.yyyy HH:mm";

        public async Task<Result<string>> Handle(UpdateAppointmentCommand request, CancellationToken cancellationToken)
        {
            Appointment? appointment = await appointmentRepository.GetByExpressionWithTrackingAsync(p => p.Id == request.Id, cancellationToken);

            if (appointment is null)
            {
                return Result<string>.Failure("Randevu bulunamadı");
            }

            DateTime startDate = DateTime.ParseExact(request.StartDate, DateFormat, CultureInfo.InvariantCulture);
            DateTime endDate = DateTime.ParseExact(request.EndDate, DateFormat, CultureInfo.InvariantCulture);

            bool isAppointmentDateNotAvailable = appointmentRepository
                .GetAll()
                .Any(p => p.Id != appointment.Id &&
                    p.DoctorId == appointment.DoctorId &&
                    p.StartDate < endDate && p.EndDate > startDate);

            if (isAppointmentDateNotAvailable)
            {
                return Result<string>.Failure("Bu tarih aralığında doktorun başka bir randevusu var");
            }

            appointment.StartDate = startDate;
            appointment.EndDate = endDate;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return "Randevu güncelleme başarılı";
        }
    }
}
