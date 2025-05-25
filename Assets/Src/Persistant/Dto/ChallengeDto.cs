using System;

namespace GreenTomato.Data
{
    [Serializable]
    public class ChallengeDto
    {
        public string Id { get; set; }
        public string PackageId { get; set; }
        public string Name { get; set; }
        public string LocalisedName { get; set; }
        public string LocalisedDescription { get; set; }
    }
}