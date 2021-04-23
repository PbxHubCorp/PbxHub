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

			User = await _localStorageService.GetItem<User>(Constant.STORAGE_ITEM_USER_KEY);
			if (User == null)
			{
				var anonymous = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity() { }));
				return anonymous;
			}

			string role = "";			
			switch (User.authLevel)
            {
				case 1:
					role = Constant.AuthLevel.Administrator.ToString();
					break;
				case 2:
					role = Constant.AuthLevel.CustomerService.ToString();
					break;
				case 3:
					role = Constant.AuthLevel.CustomerAdmin.ToString();
					break;
				case 4:
					role = Constant.AuthLevel.User.ToString();
					break;
				default:
					role = "";
					break;
            }

			// role = "Administrator";
			// role = "User";

			var identity = new ClaimsIdentity(new[]
				{
				new Claim(ClaimTypes.Name, User.firstName),
				new Claim(ClaimTypes.Email, User.email),
				new Claim(ClaimTypes.Role, role)
				}, Constant.CLAIM_AUTH_TYPE);

            var userClaimPrincipal = new ClaimsPrincipal(identity);
			var LoginInfo = new AuthenticationState(userClaimPrincipal);
			return LoginInfo;
		}

		public void Notify()
		{
			NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
		}
	}
}
