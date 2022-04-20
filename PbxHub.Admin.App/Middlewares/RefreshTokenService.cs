using System;
using System.Timers;
using Microsoft.AspNetCore.Components.Authorization;

namespace PbxHub.Admin.App.Middlewares
{
    public interface IRefreshTokenService
    {
        public event EventHandler TokenExpiring;
        public void SetRefreshTokenTimer(DateTimeOffset expiryTimeUtc);
    }

    public class RefreshTokenService : IRefreshTokenService, IDisposable
    {
        public event EventHandler TokenExpiring;
        private static Timer _refreshTokenTimer;
        private const int RefreshMarginInSeconds = 90;
        public void SetRefreshTokenTimer(DateTimeOffset expiryTimeUtc)
        {
            //refresh when it is going to expire minus a buffer margin
            var buffer = TimeSpan.FromSeconds(RefreshMarginInSeconds);
            var timeLeftBeforeRefresh = (expiryTimeUtc.DateTime - DateTime.UtcNow).Subtract(buffer);

            // time to go ahead and refresh 
            if (timeLeftBeforeRefresh <= TimeSpan.Zero)
            {
                OnRefreshToken();
                return;
            }
            
            if (_refreshTokenTimer?.Enabled == true)
            {
                _refreshTokenTimer.Stop();
            }
            _refreshTokenTimer = new Timer(timeLeftBeforeRefresh.TotalMilliseconds);
            _refreshTokenTimer.Elapsed += _refreshTokenTimer_Elapsed;
            _refreshTokenTimer.AutoReset = false;
            _refreshTokenTimer.Start();
        }

        protected virtual void OnRefreshToken()
            => TokenExpiring?.Invoke(this, EventArgs.Empty);

        private void _refreshTokenTimer_Elapsed(object sender, ElapsedEventArgs e)
            => OnRefreshToken();

        public void Dispose()
        {
            if (_refreshTokenTimer != null)
            {
                _refreshTokenTimer.Elapsed -= _refreshTokenTimer_Elapsed;
            }

            _refreshTokenTimer?.Dispose();
        }
        
    }
}