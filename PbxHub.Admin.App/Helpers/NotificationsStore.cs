using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Blazored.LocalStorage;
using Fluxor;
using MudBlazor;

namespace PbxHub.Admin.App.Helpers
{
    public record NotificationsState(List<Notification> Notifications);

    public class NotificationFeature : Feature<NotificationsState>
    {
        public override string GetName() => "Notifications Feature";

        protected override NotificationsState GetInitialState() => new(new List<Notification>());
    }

    public static class NotificationsAction
    {
        public record Init();

        public record InitFromLocalStorage(List<Notification> Notifications);

        public record Add(string Message, NotificationType NotificationType);

        public record Cache(Notification Notification);

        public record Clear();

        public record Delete(Notification Notification);

        public record UpdateLocalStorage();
    }

    public static class NotifyActionsReducers
    {
        [ReducerMethod]
        public static NotificationsState OnInitFromLocalStorage(
            NotificationsState _,
            NotificationsAction.InitFromLocalStorage action
        ) => new(new List<Notification>(action.Notifications));

        [ReducerMethod]
        public static NotificationsState OnCache(
            NotificationsState state,
            NotificationsAction.Cache action
        ) => new(new List<Notification>(state.Notifications) { action.Notification });

        [ReducerMethod]
        public static NotificationsState OnClear(
            NotificationsState state,
            NotificationsAction.Clear _
        ) => new(new List<Notification>());

        [ReducerMethod]
        public static NotificationsState OnDelete(
            NotificationsState state,
            NotificationsAction.Delete action
        )
        {
            var notifications = state.Notifications;
            notifications.Remove(action.Notification);
            return new NotificationsState(notifications);
        }
    }

    #region Effects

    public class InitEffect : Effect<NotificationsAction.Init>
    {
        private readonly ILocalStorageService _localStorageService;

        public InitEffect(ILocalStorageService localStorageService)
        {
            _localStorageService = localStorageService;
        }

        public override async Task HandleAsync(NotificationsAction.Init action, IDispatcher dispatcher)
        {
            var notificationsFromStorage =
                await _localStorageService.GetItemAsync<List<Notification>>(Constant.STORAGE_ITEM_NOTIFICATION_KEY);

            if (notificationsFromStorage != null)
            {
                dispatcher.Dispatch(new NotificationsAction.InitFromLocalStorage(notificationsFromStorage));
            }
        }
    }

    public class AddEffect : Effect<NotificationsAction.Add>
    {
        private readonly ISnackbar _snackbar;

        public AddEffect(ISnackbar snackbar)
        {
            _snackbar = snackbar;
        }

        public override async Task HandleAsync(NotificationsAction.Add action, IDispatcher dispatcher)
        {
            await Task.CompletedTask;

            var (message, notificationType) = action;

            _snackbar.Add(message, GetSeverity(notificationType));

            var notification = new Notification
            {
                Message = message,
                NotifyTime = DateTime.Now,
                Type = notificationType
            };

            dispatcher.Dispatch(new NotificationsAction.Cache(notification));
        }

        private static Severity GetSeverity(NotificationType notificationType)
        {
            return notificationType switch
            {
                NotificationType.Success => Severity.Success,
                NotificationType.Error => Severity.Error,
                _ => Severity.Warning
            };
        }
    }

    public class CacheEffect : Effect<NotificationsAction.Cache>
    {
        public override async Task HandleAsync(NotificationsAction.Cache action, IDispatcher dispatcher)
        {
            await Task.CompletedTask;
            dispatcher.Dispatch(new NotificationsAction.UpdateLocalStorage());
        }
    }

    public class ClearEffect : Effect<NotificationsAction.Clear>
    {
        public override async Task HandleAsync(NotificationsAction.Clear action, IDispatcher dispatcher)
        {
            await Task.CompletedTask;
            dispatcher.Dispatch(new NotificationsAction.UpdateLocalStorage());
        }
    }

    public class DeleteEffect : Effect<NotificationsAction.Delete>
    {
        public override async Task HandleAsync(NotificationsAction.Delete action, IDispatcher dispatcher)
        {
            await Task.CompletedTask;
            dispatcher.Dispatch(new NotificationsAction.UpdateLocalStorage());
        }
    }

    public class UpdateLocalStorageEffect : Effect<NotificationsAction.UpdateLocalStorage>
    {
        private readonly IState<NotificationsState> _state;
        private readonly ILocalStorageService _localStorageService;

        public UpdateLocalStorageEffect(IState<NotificationsState> state, ILocalStorageService localStorageService)
        {
            _state = state;
            _localStorageService = localStorageService;
        }

        public override async Task HandleAsync(NotificationsAction.UpdateLocalStorage action, IDispatcher dispatcher)
        {
            await _localStorageService.SetItemAsync(Constant.STORAGE_ITEM_NOTIFICATION_KEY,
                _state.Value.Notifications);
        }
    }

    #endregion
}