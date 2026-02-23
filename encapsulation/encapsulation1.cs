using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Incapsulation.Failures
{
    internal enum FailureType
    {
        UNEXPRECTED_SHUTDOWN,
        SHORT_NON_RESPONDING,
        HARDWARE_FAILURES,
        CONNECTION_PROBLEMS
    }

    internal class Failure
    {
        public readonly FailureType Type;
        public readonly Device Device;
        public readonly DateTime Date;

        public Failure(FailureType type, Device device, DateTime date)
        {
            this.Type = type;
            this.Device = device;
            this.Date = date;
        }

        public bool IsFailureSerious()
        {
            return (int)Type % 2 == 0;
        }
    }

    internal struct DateTime
    {
        public readonly int Year;
        public readonly int Month;
        public readonly int Day;

        public DateTime(int year, int month, int day)
        {
            this.Year = year;
            this.Month = month;
            this.Day = day;
        }

        public bool IsEarlier(DateTime before)
        {
            if (Year < before.Year) return true;
            if (Year > before.Year) return false;
            if (Month < before.Month) return true;
            if (Month > before.Month) return false;

            return Day < before.Day;
        }
    }

    internal class Device
    {
        public readonly int ID;
        public readonly string Name;

        public Device(int ID, string name)
        {
            this.ID = ID;
            this.Name = name;
        }
    }

    public class ReportMaker
    {
        public static List<string> FindDevicesFailedBeforeDateObsolete(
            int day,
            int month,
            int year,
            int[] failureTypes,
            int[] deviceId,
            object[][] times,
            List<Dictionary<string, object>> devices)
        {
            DateTime beforeDate = new DateTime(year, month, day);

            List<Failure> failureList = new List<Failure>();

            for (int i = 0; i < deviceId.Length; i++)
            {
                DateTime failureDate = new DateTime(
                    (int)times[i][2],
                    (int)times[i][1],
                    (int)times[i][0]);

                Device device = new Device(deviceId[i], (string)devices[i]["Name"]);

                Failure failure = new Failure((FailureType)failureTypes[i], device, failureDate);

                failureList.Add(failure);
            }

            List<string> result = FindDevicesFailedBeforeDate(beforeDate, failureList);

            return result;
        }

        internal static List<string> FindDevicesFailedBeforeDate(DateTime before, List<Failure> failures)
        {
            List<string> problematicDevices = new List<string>();

            foreach (Failure failure in failures)
            {
                if (failure.IsFailureSerious() && failure.Date.IsEarlier(before))
                    problematicDevices.Add(failure.Device.Name);
            }

            return problematicDevices;
        }
    }
}
