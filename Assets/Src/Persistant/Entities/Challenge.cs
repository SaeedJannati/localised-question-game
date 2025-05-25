using System;
using SQLite4Unity3d;

namespace GreenTomato.Data
{
    [Serializable]
    public class Challenge
    {
        [PrimaryKey] public string Id { get; set; }= Guid.NewGuid().ToString();
        public string PackageId { get; set; }
        public string Name { get; set; }
    }
}