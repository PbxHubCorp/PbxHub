using Microsoft.AspNetCore.Components.Authorization;
using System;
using System.Threading.Tasks;
using PbxHub.Admin.App.Helpers;
using PbxHub.Common.Auth;

namespace PbxHub.Admin.App.Services
{
    public class RefreshTokenService
    {
		private readonly AuthenticationStateProvider _authProvider;
		private readonly IAuthService _authService;
        private readonly ILocalStorageService _localStorageService;

		public RefreshTokenService(AuthenticationStateProvider authProvider, IAuthService authService, ILocalStorageService localStorageService)
		{
			_authProvider = authProvider;
			_authService = authService;
            _localStorageService = localStorageService;

        }

		public async Task<string> TryRefreshToken()
		{
            var authState = await _authProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            var exp = user.FindFirst(c => c.Type.Equals("exp")).Value;
            var expTime = DateTimeOffset.FromUnixTimeSeconds(Convert.ToInt64(exp));

            var timeUTC = DateTime.UtcNow;

            var diff = expTime - timeUTC;
            if (diff.TotalMinutes <= 2)
            {
                var token = await _localStorageService.GetItem<string>(Constant.STORAGE_ITEM_TOKEN);
                var refreshToken = await _localStorageService.GetItem<string>(Constant.STORAGE_ITEM_REFRESHTOKEN);
                TokenRequest tokenRequest = new TokenRequest
                {
                    token = token,
                    refreshToken = refreshToken
                };
                return await _authService.RefreshToken(tokenRequest);
            }

            return string.Empty;
        }
	}
}
