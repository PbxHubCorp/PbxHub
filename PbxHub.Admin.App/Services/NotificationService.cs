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
        Task AddNotification(string message, NotificationType notificationType);
        Task DeleteNotification(Notification notification);
        Task ClearNotifications();
        void ToastSuccess(string message);
        void ToastWarning(string message);
        void ToastError(string error);
        
    }
    public class NotificationService : INotificationService
    {
        public List<Notification> Notifications { get; set; } = new();
        private readonly ISnackbar _snackbar;
        private readonly ILocalStorageService _storageService;

        public NotificationService(ISnackbar snackbar, ILocalStorageService storageService)
        {
            _snackbar = snackbar;
            _storageService = storageService;
            _ = Init();
        }

        private async Task Init()
        {
            //try get from cache
            Notifications = await _storageService.GetItemAsync<List<Notification>>(Constant.STORAGE_ITEM_NOTIFICATION_KEY) 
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

            Notifications.Add(notification);
            await SetStorageKey();
        }

        public async Task DeleteNotification(Notification notification)
        {
            Notifications.Remove(notification);
            await SetStorageKey();
        }

        public async Task ClearNotifications()
        {
            Notifications.Clear();
            await SetStorageKey();
        }

        public void ToastSuccess(string message) => _ = AddNotification(message, NotificationType.Success);

        public void ToastWarning(string message) => _ = AddNotification(message, NotificationType.Warning);

        public void ToastError(string message) => _ = AddNotification(message, NotificationType.Error);
        
        private async Task SetStorageKey()
        {
            await _storageService.SetItemAsync(Constant.STORAGE_ITEM_NOTIFICATION_KEY, Notifications);
        }
    }
}