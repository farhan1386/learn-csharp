using System;

namespace Intermediate._05_StaticAndCustomTypes
{
    public class StructsAndEnums
    {
        public static void Run()
        {
            TreatmentCategory selectedTreatment = TreatmentCategory.RootCanal;
            AppointmentTimeSlot slot = new AppointmentTimeSlot(14, 30);

            Console.WriteLine("--- Dental Clinic Scheduling Desk ---");
            Console.WriteLine($"Selected Procedure: {selectedTreatment} (System ID: {(int)selectedTreatment})");
            Console.WriteLine($"Scheduled Time Slot: {slot.GetFormattedTime()}");

            AppointmentTimeSlot backupSlot = slot;
            backupSlot = new AppointmentTimeSlot(15, 00);

            Console.WriteLine($"\nOriginal Slot intact: {slot.GetFormattedTime()}");
            Console.WriteLine($"Rescheduled Backup Slot: {backupSlot.GetFormattedTime()}");

            Console.ReadLine();
        }
    }

    public enum TreatmentCategory
    {
        Checkup,
        Cleaning,
        RootCanal,
        Extraction
    }

    public readonly struct AppointmentTimeSlot
    {
        public int Hour { get; }
        public int Minute { get; }

        public AppointmentTimeSlot(int hour, int minute)
        {
            if (hour < 0 || hour > 23 || minute < 0 || minute > 59)
                throw new ArgumentOutOfRangeException("Invalid time slot.");

            Hour = hour;
            Minute = minute;
        }

        public string GetFormattedTime()
        {
            return $"{Hour:D2}:{Minute:D2}";
        }
    }
}