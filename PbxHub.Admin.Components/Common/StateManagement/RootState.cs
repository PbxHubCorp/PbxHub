namespace PbxHub.Admin.Components.Common.StateManagement
{
    public abstract record RootState(bool IsLoading = false, string? CurrentErrorMessage = null)
    {
        public bool HasError => !string.IsNullOrWhiteSpace(CurrentErrorMessage);
    }
}
