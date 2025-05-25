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
        
      [field:SerializeField]  public string Id { get; set; }= Guid.NewGuid().ToString();
      [field:SerializeField]public string Name { get; set; }
    }
    
}
