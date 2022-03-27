using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;
using Blazored.LocalStorage;
using PbxHub.Admin.App.Helpers;
using PbxHub.Common.Auth;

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
            AuthenticationStateProvider authProvider,
            ILocalStorageService localStorageService,
            IAuthService authService)
        {
            _logger = logger;
            _authProvider = authProvider;
            _localStorageService = localStorageService;
            _authService = authService;
        }

        public async Task DoWork(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(1000 * 10);

                var authState = await _authProvider.GetAuthenticationStateAsync();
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
                    var token = await _localStorageService.GetItemAsync<string>(Constant.STORAGE_ITEM_TOKEN);
                    var refreshToken = await _localStorageService.GetItemAsync<string>(Constant.STORAGE_ITEM_REFRESHTOKEN);
                    TokenRequest tokenRequest = new TokenRequest
                    {
                        token = token,
                        refreshToken = refreshToken
                    };
                    await _authService.RefreshTokenAsync(tokenRequest);
                }

                Interlocked.Increment(ref number);
                _logger.LogInformation($"Worker printing number {number}");
            }
        }
    }

    public class BackgroundRefreshToken : BackgroundService
    {
        public IServiceProvider Services { get; }

        public BackgroundRefreshToken(
            IServiceProvider services)
        {
            Services = services;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using(var scope = Services.CreateScope())
            {
                var scopedProcessingService =
                scope.ServiceProvider
                    .GetRequiredService<IRefreshToken>();

                await scopedProcessingService.DoWork(stoppingToken);
            }
        }

        public override async Task StopAsync(CancellationToken stoppingToken)
        {
            await base.StopAsync(stoppingToken);
        }
    }
}
