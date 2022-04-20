using Microsoft.AspNetCore.Components.Authorization;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using Blazored.LocalStorage;
using PbxHub.Admin.App.Helpers;

namespace PbxHub.Admin.App.Middlewares
{
    public class AuthStateProvider : AuthenticationStateProvider
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorageService;
        private static ClaimsPrincipal AnonymousUser => new(new ClaimsIdentity());

        public AuthStateProvider(HttpClient httpClient, ILocalStorageService localStorageService)
        {
            _httpClient = httpClient;
            _localStorageService = localStorageService;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {

                var token = await _localStorageService.GetItemAsync<string>(Constant.STORAGE_ITEM_TOKEN);

                if (string.IsNullOrWhiteSpace(token))
                {
                    return new AuthenticationState(AnonymousUser);
                }

                var claims = ParseClaimsFromJwt(token);
                var identity = new ClaimsIdentity(claims, Constant.JWT_AUTH_TYPE);
                var userClaimPrincipal = new ClaimsPrincipal(identity);
                var authState = new AuthenticationState(userClaimPrincipal);

                var user = authState.User;
                var exp = user.FindFirst(c => c.Type.Equals("exp")).Value;
                var expTime = DateTimeOffset.FromUnixTimeSeconds(Convert.ToInt64(exp));
                if (expTime < DateTime.UtcNow)
                {
                    return new AuthenticationState(AnonymousUser);
                }

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", token);

                return authState;
            }
            catch (Exception)
            {
                return new AuthenticationState(AnonymousUser);
            }
        }

        public void MakeUserAsAuthenticated()
        {
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        public void MakeUserAsLoggedOut()
        {
            var authState = Task.FromResult(new AuthenticationState(AnonymousUser));
            NotifyAuthenticationStateChanged(authState);
        }

        private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
        {
            var claims = new List<Claim>();
            var payload = jwt.Split('.')[1];

            var jsonBytes = ParseBase64WithoutPadding(payload);

            var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);

            claims.AddRange(keyValuePairs.Select(kvp => new Claim(kvp.Key, kvp.Value.ToString())));

            return claims;
        }

        private byte[] ParseBase64WithoutPadding(string base64)
        {
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            return Convert.FromBase64String(base64);
        }
    }
}
