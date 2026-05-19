namespace eAppointmentServer.Domain.Entities
{
    public sealed class Appointment
    {
        public Appointment()
        {
            Id = Guid.NewGuid();
        }
        public Guid Id { get; set; }

        public Guid DoctorId { get; set; }
        public Doctor? Doctor { get; set; } //bunu Appointment listesini çekmek istediğimizde doktor bilgilerine erişmek için bu prop eklendi. DoctorId üzerinden doktor bilgilerine erişilecek.
        
        public Guid PatientId { get; set; }
        public Patient? Patient { get; set; } // aynı şekilde PatitentId üzerinden patient bilgisine erişilecek, ilişkili alanımız olmaktadır.
        
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsCompleted { get; set; }
    }
}
