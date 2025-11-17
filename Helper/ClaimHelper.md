using System.Security.Claims;
using net_mvc.Models;

namespace net_mvc.Helper;

public class ClaimHelper
{
    public ClaimsPrincipal CreateClaimsPrincipal(Author author)
    {
        return new ClaimsPrincipal(new ClaimsIdentity([
            new (ClaimTypes.Email,author.Email),
            new (ClaimTypes.Name,author.Name??""),
            new (ClaimTypes.MobilePhone,author.Tel??""),
        ],"Cookie"));
    }
}