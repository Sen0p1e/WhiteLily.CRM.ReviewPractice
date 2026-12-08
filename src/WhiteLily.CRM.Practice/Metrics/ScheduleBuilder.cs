using System;
namespace WhiteLily.CRM.Metrics
{
    // ПЗ №4, Вариант 13: ScheduleBuilder.AssignShifts()
    public class ScheduleBuilder
    {
        public string AssignShifts(string role, int hoursWorked, bool isNight, bool isHoliday, bool hasOvertimeApproval)
        {
            if (hoursWorked < 0 || hoursWorked > 60) return "ERR_HOURS";
            if (hoursWorked >= 40 && !hasOvertimeApproval) return "DENIED_OVERTIME";
            if (role == "Trainee" && isNight) return "DENIED_TRAINEE_NIGHT";
            if (role == "Admin" && isHoliday) return "ASSIGNED_ONCALL";
            if (isNight && isHoliday) return "ASSIGNED_DOUBLE_NIGHT";
            if (isNight) return "ASSIGNED_NIGHT";
            if (isHoliday) return "ASSIGNED_HOLIDAY";
            return "ASSIGNED_REGULAR";
        }
    }
}
