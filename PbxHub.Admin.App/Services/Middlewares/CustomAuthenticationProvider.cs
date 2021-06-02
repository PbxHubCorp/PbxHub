using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Authorization;
using PbxHub.Admin.App.Helpers;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services.Middlewares
{
	public class CustomAuthenticationProvider : AuthenticationStateProvider
	{
		private readonly ILocalStorageService LocalStorageService;

		public LoginUser User { get; private set; }

		public CustomAuthenticationProvider(ILocalStorageService localStorageService)
		{
			LocalStorageService = localStorageService;
		}

		public async Task<string> GetTokenAsync()
		{
			User = await LocalStorageService.GetItem<LoginUser>(Constant.STORAGE_ITEM_USER_KEY);
			if (User != null)
			{
				if (DateTime.Parse(User.authExpire.ToString()) > DateTime.Now)
				{
					return User.authToken;
				}
				else
				{
					await LocalStorageService.RemoveItem(Constant.STORAGE_ITEM_USER_KEY);
					await LocalStorageService.RemoveItem(Constant.STORAGE_ITEM_WEBPHONEINFO_KEY);
				}
			}
			return null;
		}

		public override async Task<AuthenticationState> GetAuthenticationStateAsync()
		{
			var token = await GetTokenAsync();
            //token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJmaXJzdE5hbWUiOiJzdHJpbmciLCJsYXN0TmFtZSI6Impkb2VAZGVtby5jb20iLCJlbWFpbCI6InBhc3N3b3JkIiwiYXV0aExldmVsIjoiQWRtaW5pc3RyYXRvciIsImF1dGhFeHBpcmUiOiIyMDIxLTA0LTI2VDE1OjAyOjIyLjI0OVoifQ.h4mEIxyHb22jy5GFYQ0846U62H5MW_NwLQbSkdcI1l0";
            User = await LocalStorageService.GetItem<LoginUser>(Constant.STORAGE_ITEM_USER_KEY);

            if (User == null)
            {
                var anonymous = new
                    AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity() { }));
                return anonymous;
            }

            string role;
            switch (User.authLevel)
            {
                case 1:
                    role = PermissionLevel.Administrator.ToString();
                    break;
                case 2:
                    role = PermissionLevel.CustomerService.ToString();
                    break;
                case 3:
                    role = PermissionLevel.CustomerAdmin.ToString();
                    break;
                case 4:
                    role = PermissionLevel.User.ToString();
                    break;
                default:
                    role = "";
                    break;
            }

            var identity = new ClaimsIdentity(new[]
                {
					new Claim(ClaimTypes.Name, User.firstName),
					new Claim(ClaimTypes.Email, User.email),
					new Claim(ClaimTypes.Role, role)
                }, 
				Constant.CLAIM_AUTH_TYPE);

            var userClaimPrincipal = new ClaimsPrincipal(identity);
			var authState = new AuthenticationState(userClaimPrincipal);
			return authState;
		}

		public void Notify()
		{
			NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
		}
	}
}
