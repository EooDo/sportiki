using System;

namespace SportClubStart.Models
{
    //таблица с посещением 
    public class Attendance
    {
        public int Id { get; set; }
        public int SportsmanId { get; set; }//поле для выбора спортсмена
        public int CoachId { get; set; }//поле для выбора тренера
        public DateTime TrainingDate { get; set; }//выбор даты тренировки
        public bool Attended { get; set; }//выбор статуса "был/не был"
    }
}
