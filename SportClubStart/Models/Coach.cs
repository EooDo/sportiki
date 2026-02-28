using System;

namespace SportClubStart.Models
{
    //таблица с тренерами
    public class Coach
    {
        public int Id { get; set; }
        public string FullName { get; set; }//поле для фио тренера
        public string SportType { get; set; }//поле для вида спорта

        public override string ToString()
        {
            return $"{Id}: {FullName} ({SportType})";
        }
    }
}
