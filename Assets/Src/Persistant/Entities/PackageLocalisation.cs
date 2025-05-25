using System;
using SQLite4Unity3d;
using UnityEngine;

namespace GreenTomato.Data
{
    [Serializable]
    public class PackageLocalisation
    {
       
       [field:SerializeField] public int Id { get; set; }
       [field:SerializeField] public string PackageId { get; set; }
       [field:SerializeField] public int LanguageId { get; set; }
       [field:SerializeField] public string LocalisedName { get; set; }
       [field:SerializeField] public string LocalisedDescription { get; set; }
    }
}