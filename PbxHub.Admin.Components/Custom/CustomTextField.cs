using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System;
using System.Threading.Tasks;
using MudBlazor;
using MudBlazor.Extensions;
using MudBlazor.Utilities;

namespace PbxHub.Admin.Components.Custom
{
    public partial class CustomTextField<T> : MudBaseInput<T>
    {
        [Parameter] public Adornment AdornmentStart { get; set; } = Adornment.Start;

        [Parameter] public string AdornmentStartIcon { get; set; }

        [Parameter] public string AdornmentStartText { get; set; }

        [Parameter] public Color AdornmentStartColor { get; set; } = Color.Default;

        [Parameter] public Adornment AdornmentEnd { get; set; } = Adornment.End;

        [Parameter] public string AdornmentEndIcon { get; set; }

        [Parameter] public string AdornmentEndText { get; set; }

        [Parameter] public Color AdornmentEndColor { get; set; } = Color.Default;

        [Parameter] public EventCallback<MouseEventArgs> OnAdornmentStartClick { get; set; }

        [Parameter] public EventCallback<MouseEventArgs> OnAdornmentEndClick { get; set; }

        [Parameter] public string Placeholder { get; set; }

        [Parameter] public int? Counter { get; set; }

        [Parameter] public int MaxLength { get; set; } = 524288;

        [Parameter] public string Label { get; set; }

        [Parameter] public bool TextUpdateSuppression { get; set; } = true;

        [Parameter] public virtual string Pattern { get; set; }

        [Parameter] public EventCallback<WheelEventArgs> OnMouseWheel { get; set; }

        public string Standalone { get; set; }

        private ElementReference _elementReference;
        //protected string InputTypeString => InputType.ToDescriptionString();
        private string _internalText;

        protected string ControlClassname =>
           new CssBuilder("mud-input-input-control")
           .AddClass(Class)
           .Build();

        protected string Classname => GetClassname(
            () => !string.IsNullOrEmpty(Text) || !string.IsNullOrWhiteSpace(Placeholder));

        protected string InputClassname => GetInputClassname();

        protected string AdornmentStartClassname => GetAdornmentStartClassname();

        protected string AdornmentEndClassname => GetAdornmentEndClassname();

        public override async Task SetParametersAsync(ParameterView parameters)
        {
            await base.SetParametersAsync(parameters);

            _internalText = Text;
        }

        public Task SetText(string text)
        {
            _internalText = text;
            return SetTextAsync(text);
        }

        protected string GetClassname(Func<bool> shrinkWhen) =>
            new CssBuilder("mud-input")
                .AddClass($"mud-input-{Variant.ToDescriptionString()}")
                .AddClass($"mud-input-adorned-{Adornment.ToDescriptionString()}", Adornment != Adornment.None)
                .AddClass($"mud-input-margin-{Margin.ToDescriptionString()}", when: () => Margin != Margin.None)
                .AddClass("mud-input-underline", when: () => DisableUnderLine == false && Variant != Variant.Outlined)
                .AddClass("mud-shrink", when: shrinkWhen)
                .AddClass("mud-disabled", Disabled)
                .AddClass("mud-input-error", HasErrors)
                //.AddClass("mud-ltr", InputType == InputType.Email || InputType == InputType.Telephone)
                .AddClass(Class)
                .Build();

        protected string GetInputClassname() =>
            new CssBuilder("mud-input-slot")
                .AddClass("mud-input-root")
                .AddClass($"mud-input-root-{Variant.ToDescriptionString()}")
                .AddClass($"mud-input-root-adorned-{Adornment.ToDescriptionString()}", Adornment != Adornment.None)
                .AddClass($"mud-input-root-margin-{Margin.ToDescriptionString()}", when: () => Margin != Margin.None)
                .AddClass(Class)
                .Build();

        protected string GetAdornmentStartClassname() =>
            new CssBuilder("mud-input-adornment")
                .AddClass($"mud-input-adornment-{AdornmentStart.ToDescriptionString()}", AdornmentStart != Adornment.None)
                .AddClass($"mud-text", !string.IsNullOrEmpty(AdornmentText))
                .AddClass($"mud-input-root-filled-shrink", Variant == Variant.Filled)
                .AddClass(Class)
                .Build();

        protected string GetAdornmentEndClassname() =>
            new CssBuilder("mud-input-adornment")
                .AddClass($"mud-input-adornment-{AdornmentEnd.ToDescriptionString()}", AdornmentEnd != Adornment.None)
                .AddClass($"mud-text", !string.IsNullOrEmpty(AdornmentText))
                .AddClass($"mud-input-root-filled-shrink", Variant == Variant.Filled)
                .AddClass(Class)
                .Build();

        protected Task OnInput(ChangeEventArgs args)
        {
            if (!Immediate)
                return Task.CompletedTask;
            _isFocused = true;
            return SetTextAsync(args?.Value as string);
        }

        protected async Task OnChange(ChangeEventArgs args)
        {
            _internalText = args?.Value as string;
            await OnInternalInputChanged.InvokeAsync(args);
            if (!Immediate)
            {
                await SetTextAsync(args?.Value as string);
            }
        }
    }
}