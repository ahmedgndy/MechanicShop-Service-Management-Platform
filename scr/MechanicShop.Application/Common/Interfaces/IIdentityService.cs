namespace MechanicShop.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<bool> IsInRoleAsync(string userId, string role);
    Task<bool> AuthorizeAsync(string userId, string? policyName);

    Task<string?> GetUserNameAsync(string userId);
    Task<string?> GetUserIdAsync(string userName);
}