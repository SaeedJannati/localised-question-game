using Newtonsoft.Json;

namespace GreenTomato.Data
{
    public class ChallengeSeedData
    {
        [JsonProperty("random_challenges")]
        public RandomChallenge[] RandomChallenges { get; set; }

        public class RandomChallenge
        {
            [JsonProperty("english")]
            public string English { get; set; }
            [JsonProperty("russian")]
            public string Russian { get; set; }
        }
    }
}