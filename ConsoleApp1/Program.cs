using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Policlinic
{
    public class Program
    {
        static void Main()
        {
            
            Console.WriteLine("hello");

            var context = new PoliclinicDBContext();

            // string spec = "терапевт";
            // task1(context, spec);

            //task2(context);

            //task3(context);

            //task4(context);
            
            //task5(context);
            //task6(context);
            //task7(context);
            task8(context, 100);
        }

        static void task1(PoliclinicDBContext context, string specialty)
        {
            var doctors = context.Doctors
                .Where(d => d.Specialty == specialty)
                .Select(d => new
                {
                    d.Name,
                    d.Specialty,
                    PatientsCount = d.Appointments
                        .Select(a => a.PatientId)
                        .Distinct()
                        .Count()
                })
                .OrderBy(d => d.PatientsCount)
                .ThenBy(d => d.Name)
                .ToList();

            foreach(var d in doctors)
            {
                Console.WriteLine($"{d.Name} | {d.Specialty} | {d.PatientsCount}");
            }

        }

        static void task2(PoliclinicDBContext context)
        {
            var visitsByPatientName = context.Patients
                .Where(p => p.BirthYear > 1996)
                .Select(p => new
                {
                    p.Name,
                    VisitsCount = p.Appointments.Count
                })
                .ToDictionary(kv => kv.Name, kv => kv.VisitsCount);

            foreach(var kv in visitsByPatientName)
            {
                Console.WriteLine($"Patient {kv.Key} : {kv.Value} візитів");
            }
                
        }

        static void task3(PoliclinicDBContext context)
        {
            var stats = context.Appointments
                .GroupBy(a => new {a.DoctorId, a.Doctor.Name, a.Doctor.Specialty})
                .Select(g => new
                {
                    g.Key.DoctorId,
                    g.Key.Name,
                    g.Key.Specialty,
                    TotalCost = g.Sum(a => a.Cost),
                    AvgCost = g.Average(a => a.Cost),
                    MinCost = g.Min(a => a.Cost),
                    MaxCost = g.Max(a => a.Cost)
                })
                .ToList();

            foreach (var s in stats)
            {
                Console.WriteLine($"{s.Name} ({s.Specialty}): Сума={s.TotalCost}, Сер={s.AvgCost:F2}, Мін={s.MinCost}, Макс={s.MaxCost}");
            }  
        }

        static void task4(PoliclinicDBContext context)
        {
            var allPeople = context.Doctors
                .Select(d => d.Name)
                .Concat(context.Patients.Select(p => p.Name))
                .OrderBy(name => name)
                .ToList();

            foreach (var fullName in allPeople)
            {
                Console.WriteLine(fullName);
            }
        }

        static void task5(PoliclinicDBContext context)
        {
            var patientVisits = context.Appointments
                .GroupBy(a => new { a.PatientId, a.Patient.Name })
                .Select(g => new
                {
                    g.Key.PatientId,
                    g.Key.Name,
                    FirstVisit = g.Min(a => a.AppointmentDate),
                    LastVisit = g.Max(a => a.AppointmentDate)
                })
                .ToList();

            foreach (var p in patientVisits)
            {
                Console.WriteLine($"{p.Name} | Перший: {p.FirstVisit:dd.MM.yyyy} | Останній: {p.LastVisit:dd.MM.yyyy}");
            }
        }

        static void task6(PoliclinicDBContext context)
        {
            var monthlyStats = context.Appointments
                .GroupBy(a => a.AppointmentDate.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    AppointmentCount = g.Count(),
                    TotalCost = g.Sum(a => a.Cost)
                })
                .OrderByDescending(x => x.TotalCost)
                .ToList();

            foreach (var m in monthlyStats)
            {
                Console.WriteLine($"Місяць {m.Month:D2} | Прийомів: {m.AppointmentCount} | Виручка: {m.TotalCost}");
            }
        }

        static void task7(PoliclinicDBContext context)
        {
            var patients = context.Patients
                .Where(p =>
                    p.Appointments.Any(a => a.Doctor.Specialty == "терапевт") &&
                    p.Appointments.Any(a => a.Doctor.Specialty == "хірург") &&
                    !p.Appointments.Any(a => a.Doctor.Specialty == "офтальмолог") 
                    )
                .Select(p => new
                {
                    p.Id,
                    p.Name
                })
                .ToList();

            foreach (var p in patients)
            {
                Console.WriteLine($"{p.Id}: {p.Name}");
            }
        }

        static void task8(PoliclinicDBContext context, decimal minPrice)
        {
            var expensiveVisits = context.Appointments
                .AsNoTracking()
                .Where(a => a.Cost > minPrice)
                .OrderBy(a => a.AppointmentDate)
                .Select(a => new
                {
                    a.AppointmentDate,
                    PatientName = a.Patient.Name,
                    DoctorName = a.Doctor.Name,
                    a.Cost
                })
                .ToList();

            // 2. Формуємо текстовий перелік через ';' та рахуємо суму в пам'яті
            string visitsList = string.Join("; ", expensiveVisits.Select(v =>
                $"{v.AppointmentDate:dd.MM.yyyy} ({v.PatientName} -> {v.DoctorName}: {v.Cost} грн)"));

            decimal totalSum = expensiveVisits.Sum(v => v.Cost);

            string result = expensiveVisits.Count > 0
                ? $"{visitsList}; Загальна сума: {totalSum} грн"
                : "Візитів дорожчих за вказану суму не знайдено.";

            Console.WriteLine(result);
        }
    }
}