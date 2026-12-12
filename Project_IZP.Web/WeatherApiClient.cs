namespace Project_IZP.Web;

public class UserProfileDto
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public int CoinsBalance { get; set; }
    public string ActiveShip { get; set; } = "🚀";
    public string OwnedShips { get; set; } = "🚀";
}

public class FocusSessionDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime StartTime { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsSuccess { get; set; }
}

public class WeatherApiClient(HttpClient httpClient)
{
    public async Task<(UserProfileDto? User, string? Error)> RegisterAsync(string username, string password)
    {
        var response = await httpClient.PostAsJsonAsync("/api/register", new UserProfileDto { Username = username, Password = password });
        if (response.IsSuccessStatusCode)
            return (await response.Content.ReadFromJsonAsync<UserProfileDto>(), null);

        var err = await response.Content.ReadAsStringAsync();
        return (null, err.Trim('"'));
    }

    public async Task<(UserProfileDto? User, string? Error)> LoginAsync(string username, string password)
    {
        var response = await httpClient.PostAsJsonAsync("/api/login", new UserProfileDto { Username = username, Password = password });
        if (response.IsSuccessStatusCode)
            return (await response.Content.ReadFromJsonAsync<UserProfileDto>(), null);

        var err = await response.Content.ReadAsStringAsync();
        return (null, err.Trim('"'));
    }

    public async Task<UserProfileDto?> GetProfileAsync(int userId)
    {
        return await httpClient.GetFromJsonAsync<UserProfileDto>($"/api/profile/{userId}");
    }

    public async Task SaveSessionAsync(int userId, int minutes, bool isSuccess)
    {
        var session = new FocusSessionDto { UserId = userId, DurationMinutes = minutes, IsSuccess = isSuccess };
        await httpClient.PostAsJsonAsync("/api/sessions", session);
    }

    public async Task<List<FocusSessionDto>> GetSessionsAsync(int userId)
    {
        return await httpClient.GetFromJsonAsync<List<FocusSessionDto>>($"/api/sessions/{userId}") ?? [];
    }

    public async Task<(UserProfileDto? User, string? Error)> BuyOrEquipShipAsync(int userId, string shipIcon, int price)
    {
        var response = await httpClient.PostAsJsonAsync("/api/shop", new { UserId = userId, ShipIcon = shipIcon, Price = price });
        if (response.IsSuccessStatusCode)
            return (await response.Content.ReadFromJsonAsync<UserProfileDto>(), null);

        var err = await response.Content.ReadAsStringAsync();
        return (null, err.Trim('"'));
    }
}