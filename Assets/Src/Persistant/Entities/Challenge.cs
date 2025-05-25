using System;
using SQLite4Unity3d;
using UnityEngine;

namespace GreenTomato.Data
{
    [Serializable]
    public class Challenge
    {
      [field:SerializeField]  public string Id { get; set; } = Guid.NewGuid().ToString();
      [field:SerializeField]  public string PackageId { get; set; }
      [field:SerializeField]  public string Name { get; set; }
    }
}