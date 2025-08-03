using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Task07
{
    internal class Duration
    {
        #region Properties
        public int Seconds {  get; set; }
        public int Minutes { get; set; }
        public int Hours {  get; set; }
        #endregion

        #region Constructors
        public Duration() { }
        public Duration(int h, int m, int s)
        {
            Hours = h;
            Minutes = m;
            Seconds = s;
        }

        public Duration(int secs)    // 4000   
        {
            Hours = secs / 3600;  //1
            Minutes = (secs % 3600) / 60; // 6
            Seconds = ((secs % 3600) % 60) / 1; //4

        }


        #endregion

        #region Overriding Object Methods
        public override string ToString()
        {
            return $"Hours : {Hours} , Minutes : {Minutes} , Seconds : {Seconds} .";

        }

        public override int GetHashCode()
        {
            int hash = 17 ;
            hash = hash * 23 + Hours;
            hash = hash * 23 + Minutes;
            hash = hash * 23 + Seconds;
            return hash;
        }

        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            Duration other = (Duration)obj;
            return Hours == (other?.Hours ?? 0)
                && Minutes == (other?.Minutes ?? 0)
                && Seconds == (other?.Seconds ?? 0);
        }
        #endregion

        #region Overloading Operators
        public static Duration operator +(Duration a, Duration b)
        {
            return new Duration()
            {
                Hours = a.Hours + b.Hours,
                Minutes = a.Minutes + b.Minutes,
                Seconds = a.Seconds + b.Seconds
            };
        }
        public static Duration operator -(Duration a , Duration b)
        {
            if (a >= b)
                return new Duration()
                {
                    Hours = a.Hours - b.Hours,
                    Minutes = a.Minutes - b.Minutes,
                    Seconds = a.Seconds - b.Seconds
                };
            else
            {
                return new Duration()
                {
                    Hours = b.Hours - a.Hours ,
                    Minutes = b.Minutes - a.Minutes,
                    Seconds = b.Seconds - a.Seconds
                };
            }
        }

        public static Duration operator ++(Duration a)
        {
            return new Duration()
            {
                Hours = a.Hours,
                Minutes = a.Minutes + 1,
                Seconds = a.Seconds
            };
        }

        public static Duration operator --(Duration a)
        {
            return new Duration()
            {
                Hours = a.Hours,
                Minutes = a.Minutes - 1,
                Seconds = a.Seconds
            };
        }

        public static bool operator >(Duration a, Duration b)
        {
            if (a.Hours == b.Hours)
            {
                if (a.Minutes == b.Minutes) return a.Seconds > b.Seconds;
                else return a.Minutes > b.Minutes;
            }
            else return a.Hours > b.Hours;
            
        }
        public static bool operator <(Duration a, Duration b)
        {
            if (a.Hours == b.Hours)
            {
                if (a.Minutes == b.Minutes) return a.Seconds < b.Seconds;
                else return a.Minutes < b.Minutes;
            }
            else return a.Hours < b.Hours;

        }

        public static bool operator >=(Duration a, Duration b)
        {
            if (a.Hours == b.Hours)
            {
                if (a.Minutes == b.Minutes) return a.Seconds >= b.Seconds;
                else return a.Minutes > b.Minutes;
            }
            else return a.Hours > b.Hours;

        }

        public static bool operator <=(Duration a, Duration b)
        {
            if (a.Hours == b.Hours)
            {
                if (a.Minutes == b.Minutes) return a.Seconds <= b.Seconds;
                else return a.Minutes < b.Minutes;
            }
            else return a.Hours < b.Hours;

        }

        public static implicit operator bool(Duration a)
        {
            return a.Hours != 0 || a.Minutes != 0 || a.Seconds != 0;
        }

        public static explicit operator DateTime(Duration a)
        {
            return new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, a.Hours, a.Minutes, a.Seconds);
        }
        #endregion


    }
}
