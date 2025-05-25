using System;
using SQLite4Unity3d;
using UnityEngine;

namespace GreenTomato.Data
{
    [Serializable]
    public class Language
    {
        [field:SerializeField]    public int Id { get; set; }

        [field:SerializeField] public string ShortName { get; set; }
        [field:SerializeField] public string Name { get; set; }
    }
}