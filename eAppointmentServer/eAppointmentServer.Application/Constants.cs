using eAppointmentServer.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace eAppointmentServer.Application
{
    public static class Constants
    {
        public static List<AppRole> GetRoles()
        {
            List<string> roles = new()
        {
            "Admin",
            "Doctor",
            "Personel",
            "Patient"
        };

            return roles.Select(s => new AppRole() { Name = s }).ToList();
        }
    }
}
