using System;
using System.Collections;
using System.Collections.Generic;
using SQLite4Unity3d;
using UnityEngine;

namespace GreenTomato.Data
{
    [Serializable]
    public class Package
    {
        [PrimaryKey]
        public string Id { get; set; }= Guid.NewGuid().ToString();
        public string Name { get; set; }
    }
    
}
