using Fluxor;

namespace PbxHub.Admin.App.Store.Users
{
    public class LicenseTypesFeature : Feature<LicenseTypesState>
    {
        public override string GetName() => "LicenseTypes";

        protected override LicenseTypesState GetInitialState() => new(new(), new());
    }
}
