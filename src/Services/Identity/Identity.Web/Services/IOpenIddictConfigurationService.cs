namespace Identity.Web.Services;

public interface IOpenIddictConfigurationService
{
    Task<bool> EnsureScopesExistAsync();
    Task<bool> EnsureApplicationsExistAsync();
    bool ShouldForceRecreateClients();
    string GetApiClientSecret();
}

public class OpenIddictClientConfiguration
{
    public string ClientId { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? ClientSecret { get; set; }
    public string ConsentType { get; set; } = string.Empty;
    public string ClientType { get; set; } = string.Empty;
    public List<string> RedirectUris { get; set; } = new();
    public List<string> PostLogoutRedirectUris { get; set; } = new();
    public List<string> Permissions { get; set; } = new();
    public List<string> Requirements { get; set; } = new();
    public bool ForceRecreate { get; set; }
}