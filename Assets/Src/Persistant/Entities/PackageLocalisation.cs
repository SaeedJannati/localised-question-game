using System;
using SQLite4Unity3d;

namespace GreenTomato.Data
{
    [Serializable]
    public class PackageLocalisation
    {
        [PrimaryKey,AutoIncrement]
        public int Id { get; set; }
        public string PackageId { get; set; }
        public int LanguageId { get; set; }
        public string LocalisedName { get; set; }
        public string LocalisedDescription { get; set; }
    }
}