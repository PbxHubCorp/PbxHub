using Microsoft.AspNetCore.Components.Authorization;
using PbxHub.Admin.App.Helpers;
using PbxHub.Common;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PbxHub.Admin.App.Services.Middlewares
{
	public class CustomAuthenticationProvider : AuthenticationStateProvider
	{
		private readonly ILocalStorageService _localStorageService;

		public User User { get; private set; }

		public CustomAuthenticationProvider(ILocalStorageService localStorageService)
		{
			_localStorageService = localStorageService;
		}
		public override async Task<AuthenticationState> GetAuthenticationStateAsync()
		{

			User = await _localStorageService.GetItem<User>("user");
			if (User == null)
			{
				var anonymous = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity() { }));
				return anonymous;
			}

			var identity = new ClaimsIdentity(new[]
				{
				new Claim(ClaimTypes.Name, User.email),
				new Claim(ClaimTypes.Email, User.email)
				}, "Authentication");

            var userClaimPrincipal = new ClaimsPrincipal(identity);
			var loginUser = new AuthenticationState(userClaimPrincipal);
			return loginUser;
		}

		public void Notify()
		{
			NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
		}
	}
}
