using Blazor_Web_App.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace Blazor_Web_App.Components.Pages.TasksModals.SelectOfInputModals;

partial class SelectModal : ComponentBase
{
    [Inject] IStringLocalizer<SharedResources> Localizer { get; set; } = null!;

    [Parameter] public EventCallback OnSelectFormat { get; set; }

    [Parameter] public EventCallback OnSelectDefault { get; set; }

    [Parameter] public bool IsVisible { get; set; }

    [Parameter] public EventCallback OnCreated { get; set; }

    [Parameter] public EventCallback OnClose { get; set; }
}
