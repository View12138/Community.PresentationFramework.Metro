// (c) Copyright Microsoft Corporation.
// This source is subject to the Microsoft Public License (Ms-PL).
// Please see http://go.microsoft.com/fwlink/?LinkID=131993 for details.
// All other rights reserved.

#pragma warning disable IDE0130
namespace Metro.Transitions;
#pragma warning restore IDE0130

/// <summary>
/// The turnstile transition modes.
/// </summary>
public enum TurnstileTransitionMode
{
    /// <summary>
    /// The turnstile forward in transition mode.
    /// </summary>
    ForwardIn,
    /// <summary>
    /// The turnstile forward out transition mode.
    /// </summary>
    ForwardOut,
    /// <summary>
    /// The turnstile backward in transition mode.
    /// </summary>
    BackwardIn,
    /// <summary>
    /// The turnstile backward out transition mode.
    /// </summary>
    BackwardOut
};