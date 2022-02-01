using Fluxor;
using PbxHub.Admin.App.Store.Users.Actions;

namespace PbxHub.Admin.App.Store.Users.Reducers
{
    public static class LicenseTypeGetListReducer
    {
        [ReducerMethod]
        public static LicenseTypesState OnGetLicenseTypeList(LicenseTypesState state, LicenseTypeGetListAction _)
            => state with { IsLoading = true };

        [ReducerMethod]
        public static LicenseTypesState OnGetLicenseTypeListSuccess(LicenseTypesState state, LicenseTypeGetListAction.Success action)
            => state with { IsLoading = false, LicenseTypes = action.LicenseTypes };

        [ReducerMethod]
        public static LicenseTypesState OnGetLicenseTypeListFailure(LicenseTypesState state, LicenseTypeGetListAction.Failure _)
            => state with { IsLoading = false };
    }
}
