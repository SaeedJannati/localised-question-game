namespace Src.Persistant.Repository
{
    public interface ILanguageRepository
    {
        int GetLanguageIdByShortName(string shortName);
    }
}