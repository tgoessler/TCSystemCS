// *******************************************************************************
// 
//  *******   ***   ***               *
//     *     *     *                  *
//     *    *      *                *****
//     *    *       ***  *   *   **   *    **    ***
//     *    *          *  * *   *     *   ****  * * *
//     *     *         *   *      *   * * *     * * *
//     *      ***   ***    *     **   **   **   *   *
//                         *
// *******************************************************************************
//  see https://github.com/tgoessler/TCSystemCS for details.
//  Copyright (C) 2003 - 2026 Thomas Goessler. All Rights Reserved.
// *******************************************************************************
// 
//  TCSystem is the legal property of its developers.
//  Please refer to the COPYRIGHT file distributed with this source distribution.
// 
// *******************************************************************************

#region Usings

using System;
using System.Threading;
using System.Threading.Tasks;

#endregion

namespace TCSystem.Thread;

/// <summary>Represents a dedicated worker thread that executes queued actions in FIFO order.</summary>
public interface IWorkerThread
{
#region Public

    /// <summary>Queues an action for execution.</summary>
    /// <param name="action">The action to queue.</param>
    void ExecuteCommand(Action action);

    /// <summary>Queues an action with a message used when logging failures.</summary>
    /// <param name="action">The action to queue.</param>
    /// <param name="message">The diagnostic message logged if the action fails.</param>
    void ExecuteCommand(Action action, string message);

    /// <summary>Removes queued actions that have not started.</summary>
    void ClearOpenCommands();

    /// <summary>Asynchronously acquires the queue lock and queues an action.</summary>
    /// <param name="action">The action to queue.</param>
    /// <returns>A task that completes once the action has been queued.</returns>
    Task ExecuteCommandAsync(Action action);

    /// <summary>Asynchronously acquires the queue lock and queues an action with a diagnostic message.</summary>
    /// <param name="action">The action to queue.</param>
    /// <param name="message">The diagnostic message logged if the action fails.</param>
    /// <returns>A task that completes once the action has been queued.</returns>
    Task ExecuteCommandAsync(Action action, string message);

    /// <summary>Asynchronously acquires the queue lock and removes actions that have not started.</summary>
    /// <returns>A task that completes once pending actions have been cleared.</returns>
    Task ClearOpenCommandsAsync();

    /// <summary>Stops the worker, clears pending actions, and waits for the thread to terminate.</summary>
    /// <param name="timeOut">Optional maximum time to wait for the worker thread to exit, or <see langword="null" /> to wait indefinitely.</param>
    void StopThread(TimeSpan? timeOut = null);

    /// <summary>Occurs on the worker thread before its first action executes.</summary>
    event Action OnInitThread;

    /// <summary>Occurs on the worker thread when it terminates after initialization.</summary>
    event Action OnDeInitThread;

    /// <summary>Occurs when the worker enters or leaves the idle state; the argument is <see langword="true" /> when idle.</summary>
    event Action<bool> IdleEvent;

    /// <summary>Gets the number of actions waiting in the queue.</summary>
    int NumOpenActions { get; }

    /// <summary>Gets whether an action is executing or queued.</summary>
    bool IsBusy { get; }

    /// <summary>Gets the token canceled when the worker is stopped.</summary>
    CancellationToken CancellationToken { get; }

#endregion
}