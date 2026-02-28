using System;

namespace SportClubStart.Models
{
    //таблица со спортсменами 
    public class Sportsman
    {
        public int Id { get; set; }
        public string FullName { get; set; }//поле для имени спортсмена
        public DateTime Birthday { get; set; }//поле для дршки спортсмена
        public string ParentPhone { get; set; }//поле для телефона родителей

        public override string ToString()
        {
            return $"{Id}: {FullName}";
        }
    }
}
