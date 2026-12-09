using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

            task2(context);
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
    }
}