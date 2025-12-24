 using Btech.Base.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using Terrasoft.Core;

namespace Btech.Base
{
    public static class BtcCheckWorkDayHelper
    {
        //Метод возвращает ближайший рабочий день.
        public static DateTime GetWorkDate(UserConnection UserConnection, DateTime date)
        {
			DateTime workDate = date;

            var calendarId = "f0ff1f0e-f46b-1410-1787-0026185bfcd3"; // Типовий календар
            var dayTypeId = "078c9b1e-9312-43ef-b890-e5298db62827"; // Вихідний 
            int checkDayInCalendarType = 0;
            int checkDayOffType = 0;
            do
            {
                DayOfWeek dayOfWeek = workDate.DayOfWeek;
                var esqDayInCalendarObjects = BtcEntityHelperBase.GetEntities("DayInCalendar",
                new Dictionary<string, object>
                    {
                        { "Calendar.Id", calendarId },
                        { "DayOfWeek.Code", dayOfWeek.ToString() },
                        { "DayType.Id", dayTypeId }
                    },
                    new List<string> { },
                    UserConnection);

                checkDayInCalendarType = esqDayInCalendarObjects.Count();

                if (checkDayInCalendarType == 0)
                {
                    var esqDayOffObjects = BtcEntityHelperBase.GetEntities("DayOff",
                   new Dictionary<string, object>
                       {
                            { "Calendar.Id", calendarId },
                            { "Date", workDate },
                            { "DayType.Id", dayTypeId }
                       },
                   new List<string> { },
                   UserConnection);

                    checkDayOffType = esqDayOffObjects.Count();
                }

                if (checkDayOffType != 0 || 0 != checkDayInCalendarType)
                {
                    workDate = workDate.AddDays(1);
                }
            }
            while (checkDayOffType != 0 || 0 != checkDayInCalendarType);

            return workDate;
        }

        //Принимает начальнную дату и количество проверяемых дней.
        //Возвращает количетсво НЕ РАБОЧИХ дней за этот период
        public static int DaysCount(UserConnection UserConnection, DateTime beginDate, int numberDaysChecked)
        {
            int daysCount = 0;
            int checkDayInCalendarType = 0;
            int checkDayOffType = 0;

            string calendarId = "f0ff1f0e-f46b-1410-1787-0026185bfcd3"; // Типовий календар
            string dayTypeId = "078c9b1e-9312-43ef-b890-e5298db62827"; // Вихідний 
            for (int i = 0; i < numberDaysChecked; i++)
            {
                System.DayOfWeek dayOfWeek = beginDate.AddDays(i).DayOfWeek;
                var esqDayInCalendarObjects = BtcEntityHelperBase.GetEntities("DayInCalendar",
                    new Dictionary<string, object>
                        {
                            { "Calendar.Id", calendarId },
                            { "DayOfWeek.Code", dayOfWeek.ToString() },
                            { "DayType.Id", dayTypeId }
                        },
                        new List<string> { },
                        UserConnection);

                checkDayInCalendarType = esqDayInCalendarObjects.Count();

                if (checkDayInCalendarType == 0)
                {
                    var esqDayOffObjects = BtcEntityHelperBase.GetEntities("DayOff",
                        new Dictionary<string, object>
                            {
                                { "Calendar.Id", calendarId },
                                { "Date", beginDate.AddDays(i) },
                                { "DayType.Id", dayTypeId }
                            },
                        new List<string> { },
                        UserConnection);

                    checkDayOffType = esqDayOffObjects.Count();
                }

                if (checkDayOffType != 0 || 0 != checkDayInCalendarType)
                {
                    daysCount += 1;
                }
            }
            return daysCount;
        }
    }
}