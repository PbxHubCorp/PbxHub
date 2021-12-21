using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PbxHub.Admin.App.Helpers;
using PbxHub.Common.Auth;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace PbxHub.Admin.App.Services
{
    public interface IRefreshToken
    {
        Task DoWork(CancellationToken cancellationToken);
    }

    public class RefreshToken : IRefreshToken
    {
        private readonly ILogger<RefreshToken> _logger;
        private readonly AuthenticationStateProvider _authProvider;
        private readonly ILocalStorageService _localStorageService;
        private readonly IAuthService _authService;

        private int number = 0;

        public RefreshToken(
            ILogger<RefreshToken> logger,
            ILocalStorageService localStorageService)
            //AuthenticationStateProvider authProvider
            /*ILocalStorageService localStorageService,
            IAuthService authService)*/
        {
            _logger = logger;
            //_authProvider = authProvider;
            _localStorageService = localStorageService;
            //_authService = authService;*/
        }

        public async Task DoWork(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                Interlocked.Increment(ref number);
                _logger.LogInformation($"Worker printing number {number}");

                /*var authState = await _authProvider.GetAuthenticationStateAsync();
                var user = authState.User;

                var exp = user.FindFirst(c => c.Type.Equals("exp"));

                if (exp == null)
                {
                    return;
                }

                var expTime = DateTimeOffset.FromUnixTimeSeconds(Convert.ToInt64(exp.Value));

                var timeUTC = DateTime.UtcNow;

                var diff = expTime - timeUTC;
                if (diff.TotalMinutes <= 10)
                {
                    var token = await _localStorageService.GetItem<string>(Constant.STORAGE_ITEM_TOKEN);
                    var refreshToken = await _localStorageService.GetItem<string>(Constant.STORAGE_ITEM_REFRESHTOKEN);
                    TokenRequest tokenRequest = new TokenRequest
                    {
                        token = token,
                        refreshToken = refreshToken
                    };
                    await _authService.RefreshToken(tokenRequest);
                }*/

                await Task.Delay(1000 * 5);
            }
        }
    }

    public class BackgroundRefreshToken : IHostedService
    {
        private readonly IRefreshToken _refreshToken;

        public BackgroundRefreshToken(
            IRefreshToken refreshToken)
        {
            _refreshToken = refreshToken;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await _refreshToken.DoWork(cancellationToken);
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
