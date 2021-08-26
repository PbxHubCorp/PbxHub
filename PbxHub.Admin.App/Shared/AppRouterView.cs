using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using PbxHub.Admin.App.Services;

namespace PbxHub.Admin.App.Shared
{
    public partial class AppRouteView : RouteView
    {
        [Inject]
        public NavigationManager Nav { get; set; }

        protected override void Render(RenderTreeBuilder builder)
        {
            var authorize = Attribute.GetCustomAttribute(RouteData.PageType, typeof(AuthorizeAttribute)) != null;
            if (authorize)
            {
                Nav.NavigateTo($"{Nav.BaseUri}account/login");
            }
            else
            {
                base.Render(builder);
            }
        }
    }
}