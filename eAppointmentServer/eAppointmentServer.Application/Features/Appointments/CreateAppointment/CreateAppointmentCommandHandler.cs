using eAppointmentServer.Domain.Entities;
using eAppointmentServer.Domain.Repositories;
using GenericRepository;
using MediatR;
using System.Globalization;
using TS.Result;

namespace eAppointmentServer.Application.Features.Appointments.CreateAppointment
{
    internal sealed class CreateAppointmentCommandHandler(
        IAppointmentRepository appointmentRepository,
        IPatientRepository patientRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<CreateAppointmentCommand, Result<string>>
    {
        private const string DateFormat = "MM.dd.yyyy HH:mm";

        public async Task<Result<string>> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
        {
            DateTime startDate = DateTime.ParseExact(request.StartDate, DateFormat, CultureInfo.InvariantCulture);
            DateTime endDate = DateTime.ParseExact(request.EndDate, DateFormat, CultureInfo.InvariantCulture);

            bool isAppointmentDateNotAvailable = appointmentRepository
                .GetAll()
                .Any(p => p.DoctorId == request.DoctorId &&
                    p.StartDate < endDate && p.EndDate > startDate);

            if (isAppointmentDateNotAvailable)
            {
                return Result<string>.Failure("Bu tarih aralığında doktorun başka bir randevusu var");
            }

            Patient patient = new();

            if (request.PatientId is null)
            {
                if (patientRepository.Any(p => p.IdentityNumber == request.IdentityNumber))
                {
                    return Result<string>.Failure("Bu Kimlik Numarası hala kullanılıyor");
                }

                patient = new()
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    IdentityNumber = request.IdentityNumber,
                    City = request.City,
                    Town = request.Town,
                    FullAddress = request.FullAddress
                };

                await patientRepository.AddAsync(patient, cancellationToken);
            }

            Appointment appointment = new()
            {
                DoctorId = request.DoctorId,
                PatientId = request.PatientId ?? patient.Id,
                StartDate = startDate,
                EndDate = endDate,
                IsCompleted = false
            };

            await appointmentRepository.AddAsync(appointment, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return "Randevu başarıyla oluşturuldu";
        }
    }
}
