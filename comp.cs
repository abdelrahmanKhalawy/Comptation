using System;

namespace SimpleClinic
{
  class Patient
  {
    public int Id;
    public string FirstName;
    public string LastName;
    public int Age;
    public string Phone;
  }

  class Appointment
  {
    public int Id;
    public int PatientId;
    public string DoctorName;
    public DateTime Date;
    public string Status;
  }

  class Program
  {
    static void Main(string[] args)
    {
      List<Patient> patients = new List<Patient>();
      List<Appointment> appointments = new List<Appointment>();

      int patientCounter = 1;
      int appointmentCounter = 1;

      while (true)
      {
        Console.WriteLine("\n==== Clinic System ====");
        Console.WriteLine("1- Add Patient");
        Console.WriteLine("2- List Patients");
        Console.WriteLine("3- Search Patient");
        Console.WriteLine("4- Create Appointment");
        Console.WriteLine("5- View Patient Appointments");
        Console.WriteLine("6- Update Appointment Status");
        Console.WriteLine("7- Exit");

        string choice = Console.ReadLine();

        if (choice == "1")
        {
          Patient p = new Patient();

          p.Id = patientCounter++;

          Console.Write("First Name: ");
          p.FirstName = Console.ReadLine();

          Console.Write("Last Name: ");
          p.LastName = Console.ReadLine();

          Console.Write("Age: ");
          p.Age = int.Parse(Console.ReadLine());

          Console.Write("Phone: ");
          p.Phone = Console.ReadLine();

          if (p.Phone == "")
          {
            Console.WriteLine("Phone cannot be empty.");
          }
          else
          {
            patients.Add(p);
            Console.WriteLine("Patient added successfully.");
          }
        }

        else if (choice == "2")
        {
          for (int i = 0; i < patients.Count; i++)
          {
            Console.WriteLine("ID: " + patients[i].Id +
                ", Name: " + patients[i].FirstName + " " + patients[i].LastName +
                ", Age: " + patients[i].Age);
          }
        }

        else if (choice == "3")
        {
          Console.Write("Enter name to search: ");
          string search = Console.ReadLine().ToLower();

          for (int i = 0; i < patients.Count; i++)
          {
            string fullName = (patients[i].FirstName + " " + patients[i].LastName).ToLower();

            if (fullName.Contains(search))
            {
              Console.WriteLine("ID: " + patients[i].Id +
                  ", Name: " + patients[i].FirstName + " " + patients[i].LastName);
            }
          }
        }

        else if (choice == "4")
        {
          Console.Write("Patient ID: ");
          int pid = int.Parse(Console.ReadLine());

          bool found = false;

          for (int i = 0; i < patients.Count; i++)
          {
            if (patients[i].Id == pid)
            {
              found = true;
              break;
            }
          }

          if (!found)
          {
            Console.WriteLine("Patient not found.");
          }
          else
          {
            Appointment a = new Appointment();
            a.Id = appointmentCounter++;
            a.PatientId = pid;

            Console.Write("Doctor Name: ");
            a.DoctorName = Console.ReadLine();

            Console.Write("Date (yyyy-MM-dd HH:mm): ");
            a.Date = DateTime.Parse(Console.ReadLine());

            if (a.Date < DateTime.Now)
            {
              Console.WriteLine("Date cannot be in the past.");
            }
            else
            {
              a.Status = "Scheduled";
              appointments.Add(a);
              Console.WriteLine("Appointment created.");
            }
          }
        }

        else if (choice == "5")
        {
          Console.Write("Patient ID: ");
          int pid = int.Parse(Console.ReadLine());

          for (int i = 0; i < appointments.Count; i++)
          {
            if (appointments[i].PatientId == pid)
            {
              Console.WriteLine("Appointment ID: " + appointments[i].Id +
                  ", Doctor: " + appointments[i].DoctorName +
                  ", Date: " + appointments[i].Date +
                  ", Status: " + appointments[i].Status);
            }
          }
        }

        else if (choice == "6")
        {
          Console.Write("Appointment ID: ");
          int aid = int.Parse(Console.ReadLine());

          for (int i = 0; i < appointments.Count; i++)
          {
            if (appointments[i].Id == aid)
            {
              Console.Write("Enter Status (Completed / Cancelled): ");
              string newStatus = Console.ReadLine();

              if (newStatus == "Completed" || newStatus == "Cancelled")
              {
                appointments[i].Status = newStatus;
                Console.WriteLine("Status updated.");
              }
              else
              {
                Console.WriteLine("Invalid status.");
              }
            }
          }
        }

        // ===============================
        // Exit
        // ===============================
        else if (choice == "7")
        {
          break;
        }
      }
    }
  }
}