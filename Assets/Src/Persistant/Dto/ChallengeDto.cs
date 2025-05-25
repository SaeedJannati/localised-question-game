using System;
using UnityEngine;

namespace GreenTomato.Data
{
    [Serializable]
    public class ChallengeDto
    {
       [field:SerializeField] public string Id { get; set; }
       [field:SerializeField] public string PackageId { get; set; }
       [field:SerializeField] public string Name { get; set; }
       [field:SerializeField] public string LocalisedName { get; set; }
       [field:SerializeField] public string LocalisedDescription { get; set; }
    }
}