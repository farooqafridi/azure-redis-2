using azureredis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

var connectionString =
    "farooq-redis.westus2.redis.azure.net:10000,password=ZwkNJg5mWcm298nEh_ip4TmOjeST6-EoZAZCADQzojA=,ssl=True,abortConnect=False";

var dbconnectionString =
    "Data Source=DESKTOP-AE7G9LP;Initial Catalog=CompanyDB;Integrated Security=True;TrustServerCertificate=True;";


//IConnectionMultiplexer redis =
//    await ConnectionMultiplexer.ConnectAsync(connectionString);

//IRedisCacheService cache =
//    new RedisCacheService(redis);

//await cache.SetAsync(
//    "name",
//    "Farooq",
//    TimeSpan.FromMinutes(10));

//var value = await cache.GetAsync<string>("name");

//Console.WriteLine(value);

////await cache.RemoveAsync("name");



var services = new ServiceCollection();

services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(dbconnectionString));

services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    return ConnectionMultiplexer.Connect(
        connectionString);
});

services.AddSingleton<IRedisCacheService, RedisCacheService>();

services.AddMemoryCache();

services.AddSingleton<RedisCacheService>();

services.AddScoped<ICountryService, CountryService>();

var provider = services.BuildServiceProvider();

var cache = provider.GetRequiredService<IRedisCacheService>();
var countryService = provider.GetRequiredService<ICountryService>();

var subscriber = cache.GetSubscriber();

await subscriber.SubscribeAsync(
    "cache-invalidation",
    (channel, message) =>
    {
        Console.WriteLine($"Received: {message}");
    });

//await cache.SetAsync("city", "Lahore");

//string? city = await cache.GetAsync<string>("city");

//Console.WriteLine(city);
var countries = await countryService.GetCountries();

foreach (var country in countries)
{
    Console.WriteLine($"{country.Id} - {country.Name} ({country.Code})");
}


Console.ReadLine();

var employee = new Employee
{
    Id = 1,
    Name = "John",
    Salary = 5000
};

//await cache.SetAsync(
//    "employee:1",
//    employee,
//    TimeSpan.FromHours(1));

//Employee? cached =
//    await cache.GetAsync<Employee>("employee:1");

//Console.WriteLine(cached!.Name);
//Console.WriteLine(cached.Salary);