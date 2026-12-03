using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Razor.Internal;

namespace Nextudy.Infrastructure;

/// <summary>Base class for all views: exposes the current UTC time from the injected TimeProvider.</summary>
public abstract class NextudyPage<TModel> : RazorPage<TModel>
{
    [RazorInject]
    public TimeProvider Clock { get; set; } = TimeProvider.System;

    // ReSharper disable once InconsistentNaming
    protected DateTime nowUtc => Clock.GetUtcNow().UtcDateTime;
}
