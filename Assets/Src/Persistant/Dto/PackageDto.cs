using UnityEngine;

namespace GreenTomato.Data
{
    public class PackageDto
    {
        [field:SerializeField] public string Id { get; set; }
        [field:SerializeField] public string Name { get; set; }
        [field:SerializeField] public string LocalisedName { get; set; }
        [field:SerializeField] public string LocalisedDescription { get; set; }
    }
}