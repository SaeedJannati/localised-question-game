namespace Src.Persistant.Repository
{
    public class LanguageRepository : ILanguageRepository
    {
        private readonly DataService _dataService;

        public LanguageRepository(DataService dataService)
        {
            _dataService = dataService;
        }

        public int GetLanguageIdByShortName(string shortName)
        {
            if (string.IsNullOrEmpty(shortName))
                return -1;

            return _dataService.Connection.ExecuteScalar<int>(
                "SELECT Id FROM Language WHERE ShortName = ? LIMIT 1", shortName);
        }
    }
}