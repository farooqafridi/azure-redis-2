namespace azureredis
{
    public interface ICountryService
    {
        Task<List<Country>> GetCountries();

        Task UpdateCountry(Country country);

    }
}