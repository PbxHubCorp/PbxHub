using Fluxor;

namespace PbxHub.Admin.App.Store.Users
{
    public class AuthLevelsFeature : Feature<AuthLevelsState>
    {
        public override string GetName() => "AuthLevles";

        protected override AuthLevelsState GetInitialState() => new(new(), new());
    }
}
