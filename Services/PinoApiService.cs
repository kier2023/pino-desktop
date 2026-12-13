
// TEMP TEST FILE - AI GENERATED - IF IT CRASHES YOUR MACHINE, IT'S YOUR FAULT.
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using PinoDesktop.Models;

namespace PinoDesktop.Services;

public sealed class PinoApiService : IDisposable
{
    private const string NowEndpoint =
        "https://pinos.world/api/v1/now";

    public static readonly TimeSpan RefreshInterval =
        TimeSpan.FromSeconds(15);

    public static readonly TimeSpan RetryInterval =
        TimeSpan.FromMinutes(1);

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient = new(
        new HttpClientHandler
        {
            AllowAutoRedirect = false
        })
    {
        Timeout = TimeSpan.FromSeconds(10),
        MaxResponseContentBufferSize = 64 * 1024
    };

    public async Task<PinoState> GetStateAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync(
            NowEndpoint,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        var state = await response.Content
            .ReadFromJsonAsync<PinoState>(
                JsonOptions,
                cancellationToken
            );

        if (state is null ||
            state.Version != 1 ||
            state.Feeling is null ||
            state.Needs is null ||
            state.World is null ||
            string.IsNullOrWhiteSpace(state.Name))
        {
            throw new JsonException(
                "Pino returned an invalid or unsupported response."
            );
        }

        return state;
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}
