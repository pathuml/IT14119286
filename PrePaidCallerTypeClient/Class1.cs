using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PrePaidCallerTypeClient;

public sealed class ResponseHeader
{
    [JsonPropertyName("responseCode")] public string? ResponseCode { get; set; }
    [JsonPropertyName("responseDescription")] public string? ResponseDescription { get; set; }
    [JsonPropertyName("transactionId")] public string? TransactionId { get; set; }
    [JsonPropertyName("oracleRowId")] public string? OracleRowId { get; set; }
}

public sealed class PrePaidCallerTypeRequest
{
    [JsonPropertyName("responseHeader")] public ResponseHeader ResponseHeader { get; set; } = new();

    // API requires a Mobile field; include it explicitly
    [JsonPropertyName("Mobile")] public string Mobile { get; set; } = string.Empty;

    [JsonPropertyName("caller_type")] public string? CallerType { get; set; }
    [JsonPropertyName("pkg")] public string? Pkg { get; set; }
    [JsonPropertyName("classification")] public string? Classification { get; set; }
    [JsonPropertyName("cbcUsageFlag")] public bool? CbcUsageFlag { get; set; }
    [JsonPropertyName("colActiveCBCMobiles")] public object? ColActiveCbcMobiles { get; set; }
    [JsonPropertyName("colUsageEntitys")] public object? ColUsageEntitys { get; set; }
    [JsonPropertyName("cbcResponseCode")] public string? CbcResponseCode { get; set; }
    [JsonPropertyName("cbcResponseDescription")] public string? CbcResponseDescription { get; set; }
    [JsonPropertyName("ivrLang")] public string? IvrLang { get; set; }
    [JsonPropertyName("altDealer")] public bool? AltDealer { get; set; }
    [JsonPropertyName("channelPatner")] public bool? ChannelPatner { get; set; }
}

public sealed class PrePaidCallerTypeResponse
{
    [JsonPropertyName("responseHeader")] public ResponseHeader? ResponseHeader { get; set; }
    [JsonPropertyName("caller_type")] public string? CallerType { get; set; }
    [JsonPropertyName("pkg")] public string? Pkg { get; set; }
    [JsonPropertyName("classification")] public string? Classification { get; set; }
    [JsonPropertyName("cbcUsageFlag")] public bool? CbcUsageFlag { get; set; }
    [JsonPropertyName("colActiveCBCMobiles")] public object? ColActiveCbcMobiles { get; set; }
    [JsonPropertyName("colUsageEntitys")] public object? ColUsageEntitys { get; set; }
    [JsonPropertyName("cbcResponseCode")] public string? CbcResponseCode { get; set; }
    [JsonPropertyName("cbcResponseDescription")] public string? CbcResponseDescription { get; set; }
    [JsonPropertyName("ivrLang")] public string? IvrLang { get; set; }
    [JsonPropertyName("altDealer")] public bool? AltDealer { get; set; }
    [JsonPropertyName("channelPatner")] public bool? ChannelPatner { get; set; }
}

public sealed class PrePaidCallerTypeApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient httpClient;
    private readonly Uri endpointUri;

    public PrePaidCallerTypeApiClient(HttpClient httpClient, string baseAddress = "http://172.27.41.56:8080/CRMServices/ivr/prePaidCallerType")
    {
        this.httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        endpointUri = new Uri(baseAddress);
    }

    public async Task<PrePaidCallerTypeResponse?> SendAsync(string mobile, string? ivrLang = "2002", CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(mobile))
        {
            throw new ArgumentException("Mobile must be provided", nameof(mobile));
        }

        var payload = new PrePaidCallerTypeRequest
        {
            ResponseHeader = new ResponseHeader
            {
                ResponseCode = "1111",
                ResponseDescription = "Success Transaction.",
                TransactionId = null,
                OracleRowId = null
            },
            Mobile = mobile,
            CallerType = "CUSTOMER",
            Pkg = null,
            Classification = null,
            CbcUsageFlag = false,
            ColActiveCbcMobiles = null,
            ColUsageEntitys = null,
            CbcResponseCode = null,
            CbcResponseDescription = null,
            IvrLang = ivrLang ?? "2002",
            AltDealer = false,
            ChannelPatner = false
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, endpointUri)
        {
            Content = JsonContent.Create(payload, options: JsonOptions)
        };

        using var response = await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<PrePaidCallerTypeResponse>(JsonOptions, cancellationToken).ConfigureAwait(false);
        return result;
    }
}
