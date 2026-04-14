using System;
using System.Collections.Generic;
using System.Text;

namespace BupaBooks.Application.Options
{
    public class GroupBookOptions
    {
        /// <summary>
        /// Gets or sets the minimum age required to be considered an adult.
        /// </summary>
        public int AdultMinAge { get; set; } = 18; //default value, can be overridden by configuration

        public int ToddlerMaxAge { get; set; } = 4;//for future reference
    }

    public static class Filters
    {
        public enum Types{
            HardCover,
            EBooks,
            Paperback 
        }


        public static string[] GetFilterType(bool isHardCover = false, bool isPaperback = false, bool isEBooks = false)
        {
            var filters = new List<string>();
            if(isHardCover)
            {
                filters.Add(Types.HardCover.ToString());
            }
            if(isPaperback)
            {
                filters.Add(Types.Paperback.ToString());
            }
            if(isEBooks)
            {
                filters.Add(Types.EBooks.ToString());
            }
            return filters.ToArray();
        }
    }
}
