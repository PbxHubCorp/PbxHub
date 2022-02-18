using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Blazored.LocalStorage;
using MudBlazor;
using PbxHub.Admin.App.Helpers;

namespace PbxHub.Admin.App.Services
{
    public interface INotificationService
    {
        /// <summary>
        /// Total number of <see cref="Notifications"/>
        /// </summary>
        int Total { get; }
        
        List<Notification> Notifications { get; }
        
        /// <summary>
        /// Event to signal changes to <see cref="Notifications"/>
        /// </summary>
        event EventHandler ? CollectionChanged;
        
        /// <summary>
        /// Checks LocalStorage and populates collection with any cached notifications
        /// </summary>
        /// <returns></returns>
        Task InitFromLocalStorage();
        
        /// <summary>
        /// Toasts notification and adds to local storage
        /// </summary>
        /// <param name="message"></param>
        /// <param name="notificationType"></param>
        /// <returns></returns>
        Task AddNotification(string message, NotificationType notificationType);
        
        /// <summary>
        /// Removes specified notification from collection and local storage
        /// </summary>
        /// <param name="notification"></param>
        /// <returns></returns>
        Task DeleteNotification(Notification notification);
        
        /// <summary>
        /// Clears all notifications from collection and local storage
        /// </summary>
        /// <returns></returns>
        Task ClearNotifications();
        
        /// <summary>
        /// Opens a success snackbar.
        /// Fires <see cref="AddNotification"/>
        /// <seealso cref="AddNotification"/>
        /// </summary>
        /// <param name="message"></param>
        Task OpenSuccessAsync(string message);

        /// <summary>
        /// Opens a warning snackbar.
        /// Fires <see cref="AddNotification"/>
        /// <seealso cref="AddNotification"/>
        /// </summary>
        /// <param name="message"></param>
        Task OpenWarningAsync(string message);
        
        /// <summary>
        /// Opens a error snackbar.
        /// Fires <see cref="AddNotification"/>
        /// <seealso cref="AddNotification"/>
        /// </summary>
        /// <param name="error"></param>
        Task OpenErrorAsync(string error);
        
    }
    /// <summary>
    /// <inheritdoc cref="INotificationService"/>
    /// </summary>
    public class NotificationService : INotificationService
    {
        private List<Notification> _notifications;
        public int Total => Notifications.Count;
        public List<Notification> Notifications => _notifications.ToList();
        public event EventHandler? CollectionChanged;
        
        private readonly ISnackbar _snackbar;
        private readonly ILocalStorageService _storageService;

        public NotificationService(ISnackbar snackbar, ILocalStorageService storageService)
        {
            _notifications = new List<Notification>();
            _snackbar = snackbar;
            _storageService = storageService;
        }

        public async Task InitFromLocalStorage()
        {
            //try get from cache
            _notifications = await _storageService.GetItemAsync<List<Notification>>(Constant.STORAGE_ITEM_NOTIFICATION_KEY)  
                            ?? new List<Notification>();
        }

        public async Task AddNotification(string message, NotificationType notificationType)
        {
            var severity = notificationType switch
            {
                NotificationType.Success => Severity.Success,
                NotificationType.Error => Severity.Error,
                _ => Severity.Warning
            };

            _snackbar.Add(message, severity);

            var notification = new Notification
            {
                Message = message,
                NotifyTime = DateTime.Now,
                Type = notificationType
            };

            _notifications.Add(notification);
            CollectionChanged?.Invoke(this, EventArgs.Empty);
            await SetStorageKey();
        }

        public async Task DeleteNotification(Notification notification)
        {
            _notifications.Remove(notification);
            CollectionChanged?.Invoke(this, EventArgs.Empty);
            await SetStorageKey();
        }

        public async Task ClearNotifications()
        {
            _notifications.Clear();
            CollectionChanged?.Invoke(this, EventArgs.Empty);
            await SetStorageKey();
        }

        public Task OpenSuccessAsync(string message) => AddNotification(message, NotificationType.Success);
        
        public Task OpenWarningAsync(string message) => AddNotification(message, NotificationType.Warning);

        public Task OpenErrorAsync(string message) => AddNotification(message, NotificationType.Error);
        
        private async Task SetStorageKey() => await _storageService.SetItemAsync(Constant.STORAGE_ITEM_NOTIFICATION_KEY, Notifications);
    }
}