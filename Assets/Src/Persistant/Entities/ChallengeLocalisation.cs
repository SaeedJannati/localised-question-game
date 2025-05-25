using System;
using SQLite4Unity3d;

namespace GreenTomato.Data
{
    [Serializable]
    public class ChallengeLocalisation
    {
        [PrimaryKey,AutoIncrement]
        public int Id { get; set; }
        public string ChallengeId { get; set; }
        public int LanguageId { get; set; }
        public string LocalisedName { get; set; }
        public string LocalisedDescription { get; set; }
    }
}