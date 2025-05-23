using SQLite4Unity3d;

namespace GreenTomato.Data
{
    public class Language
    {
        [PrimaryKey]
        public int Id { get; set; }

        [MaxLength(2)] public string ShortName { get; set; }
        [MaxLength(30)] public string Name { get; set; }
    }
}