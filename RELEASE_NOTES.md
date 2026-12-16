### 6.0.0-beta012 - December 16, 2026

- [`Async.catch`/`catchWith` FSharp.Core 11.0.200 consistency update](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/402) Credits @bartelink
    - fix(Async)!: `catch`/`catchWith` propagate (i.e., do NOT trap) `OperationCanceledException`/`TaskCanceledException`.
        - Updating to align with [FSharp.Core 11.0.200 PR](https://github.com/dotnet/fsharp/pull/21030).
        - KEY BEHAVIOR: `Async.catch` shim (in TFMs before `net11`) does NOT trap `OperationCanceledException`/`TaskCanceledException` e.g. resulting from e.g. an `Async.Await` of a canceled `Task` as `Error`.
        - KEY BEHAVIOR: `Async.catchWith` shim (in TFMs before `net11`) does NOT pass `OperationCanceledException`/`TaskCanceledException` e.g. resulting from e.g. an `Async.Await` of a canceled `Task` to the `handler`.
        - (This is now consistent with the `Task`.`catch`/`catchWith` semantics).
        - NOTE: an app targeting `net11` (where no `FSharp.Core` shimming will be in effect) with an SDK before `11.0.200` will use the outgoing `FSharp.Core` semantics unless you force the `FSharp.Core` library reference to `11.0.200` or later.
        - NOTE: Fable Python output needs Fable `6.0.0-beta.3` or later. Earlier Fable versions report `FABLE0112` for the `OperationCanceledException` type test and compile it to `False` ([fable-compiler/Fable#5438](https://github.com/fable-compiler/Fable/pull/5438)).

### 6.0.0-beta011 - November 24, 2026

- [Add preview runtime-async task builders for .NET 11](https://github.com/demystifyfp/FsToolkit.ErrorHandling/issues/392) Credits @TheAngryByrd
    - The preview cancellable builders check the invocation token after each successful asynchronous move. If cancellation occurs during the move, the builder disposes the enumerator and skips the loop body. With a bind-free body, the existing builders can continue until the enumerator stops supplying items.

- [`Array+List+Seq.traverseResultA`, `Array+List+Seq.traverseResultM`: Performance/memory tuning](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/383) Credits @bartelink
    - Resolves [#167](https://github.com/demystifyfp/FsToolkit.ErrorHandling/issues/167)

### 6.0.0-beta010 - November 23, 2026

- [Honor ConfigureAwait(false) in the task builders](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/399) Credits @TheAngryByrd
    - fix: in `taskResult`, `taskValidation`, `taskOption`, `taskValueOption`, `valueTaskValueOption`, and their `background` variants, a bind (`let!`, `do!`, `use!`, `match!`, `return!`) of a plain awaitable now awaits the awaiter of that awaitable, as `task { }` does. Before, the builder awaited a new task that wrapped the awaitable. Fixes [#398](https://github.com/demystifyfp/FsToolkit.ErrorHandling/issues/398).
    - Behavior change: when such an awaitable has `ConfigureAwait(false)` and is not complete, the builder does not request a return to the captured `SynchronizationContext` after the bind. Before, it did. UI code that touches a control after such a bind, including in a `finally` block after `return!`, must remove `ConfigureAwait(false)` or return to the UI thread itself.
    - Behavior change: in `let!`, `do!`, `use!`, `match!`, and `return!`, the `GetAwaiter` member of a custom awaitable now runs in the computation expression, as in `task { }`. An `AsyncLocal` value that it sets is now visible to the code after the bind. In `and!`, `GetAwaiter` still runs in a separate task.
    - Behavior change: `and!` of a plain awaitable now gets its awaiter after F# evaluates all `and!` operands. Each operand still starts without waiting for an earlier operand to complete, so the operands run at the same time. With more than two operands, F# nests the merges, so the last two operands get their awaiters first: for three operands, the order is 2, 3, 1. Before, each operand got its awaiter, and registered its continuation if it was not complete, before F# evaluated the next operand. If an operand expression throws, the builder does not await the operands before it. Code that observes when `GetAwaiter`, `IsCompleted`, or `OnCompleted` runs can see the difference, for example a custom awaitable or a `SynchronizationContext` that counts its posts.
    - `and!` still continues on the captured context, as `and!` in `task { }` does.
    - BREAKING (source and binary): the `Source` member for a plain awaitable now returns `PlainAwaitable<_>`, not a task. In `taskResult` and `taskValidation`, it also has one type parameter less. Code that calls this `Source` directly, and compiled quotations of such a call, must change. Extension members that a consumer adds to the builder types and that take the task that this `Source` returned before (a custom `Bind`, `BindReturn`, `ReturnFrom`, or `MergeSources`) no longer apply to plain awaitables. F# then selects the library member, so such code can compile and give a different value.
    - The changed members are `inline`. Assemblies that were compiled against an earlier version keep the old behavior until they are compiled again.

### 6.0.0-beta009 - November 20, 2026

- [Drop FsToolkit.ErrorHandling.JobResult and the Hopac dependency](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/393) Credits @TheAngryByrd
    - BREAKING: `FsToolkit.ErrorHandling.JobResult` (`JobResult`, `JobOption`, `JobResultOption`, and the `List`, `Result`, and `Job` functions for Hopac, such as `Result.sequenceJob`) is no longer published. Hopac has had no release since 0.5.1 (July 2021). `6.0.0-beta008` and the 5.x versions stay on nuget.org. Move to `taskResult` or `asyncResult`, `taskOption` or `asyncOption`, and `taskResultOption` or `asyncResultOption`, or stay on those versions.
- [Update IcedTasks from 0.11.8 to 0.11.10](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/394) Credits @TheAngryByrd
    - `FsToolkit.ErrorHandling.IcedTasks` depends on IcedTasks 0.11.10. On `net9.0`, IcedTasks 0.11.8 depended on the prerelease `FSharp.Core 9.0.300-beta.25181.1`. IcedTasks 0.11.10 depends on `FSharp.Core 9.0.300`. The FSharp.Core minimum of each target framework does not change.

### 6.0.0-beta008 - November 19, 2026

- [Fix Array and Seq for WebSharper, and run the tests under WebSharper](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/389) Credits @TheAngryByrd
    - fix: `Array.traverseResultM`, `Array.traverseAsyncResultM`, `Seq.traverseResultM'`, and `Seq.traverseAsyncResultM'` keep the first error in a `voption`, not in `Unchecked.defaultof`. WebSharper can now compile them. The .NET-only `Seq.traverseTaskResultM'` gets the same change.
    - fix: `List`, `Array`, and `Seq` functions raise `ArgumentNullException` directly, not through `nullArg`. WebSharper has no translation of `nullArg`. The exception is the same.
    - test: CI runs the `FsToolkit.ErrorHandling` tests under WebSharper in Node.js, with a proxy project that compiles `FsToolkit.ErrorHandling.Sources`.
    - docs: How to make a WebSharper proxy project from `FsToolkit.ErrorHandling.Sources`.
    - build: `SourcesTest` and `WebSharperTest` pack `FsToolkit.ErrorHandling.Sources` with a local test version that differs from the release version, so that a restore cannot take the published package. `SourcesTest` checks that the test package has the same source and build files as the release package.

### 6.0.0-beta007 - November 17, 2026

- [feat(Sources): Add FsToolkit.ErrorHandling.Sources source package](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/382) Credits @TheAngryByrd
    - New `FsToolkit.ErrorHandling.Sources` package that compiles the `FsToolkit.ErrorHandling` source code inside your project, with a configurable namespace and visibility
- [docs: Update the SDK, runtime, and Python requirements](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/387) Credits @TheAngryByrd

### 6.0.0-beta006 - November 17, 2026

- [Read the DisposeAsync result in async builders when it completes successfully](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/386) Credits @TheAngryByrd
    - fix: `use` in `asyncResult`, `asyncOption`, `asyncResultOption`, `parallelAsyncResult`, and `parallelAsyncValidation` now calls `GetResult` on a `DisposeAsync` `ValueTask` that completed successfully. Recompile assemblies that inline these builders.

### 6.0.0-beta005 - November 17, 2026

- [`Async.Await`, `Async.StartTaskImmediate`, `Task.startAsyncImmediate`, `Async`+`Task`+`ValueTask` shims and related obsoletions](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/373) Credits @bartelink
  - feat(Async, Task, ValueTask): `result`. Replaces `singleton`; aligned with FSharp.Core >= 11 naming.  
  - BREAKING(Task)!: `catch` returns `Task<Result<_,_>>` (was `Task<Choice<_,_>>`) to match FSharp.Core >= 11.
  - NOTE BEHAVIOR CHANGE(Task): `map` on an already completed task runs the mapper at once. If the mapper throws `OperationCanceledException`, the result is now `Faulted` (was `Canceled`), as in FSharp.Core >= 11. A task that is still running gives `Canceled` as before.
  - BREAKING(Async, Task, Option)!: Add `RequiresExplicitTypeArguments` to `ignore` align with FSharp.Core Task/Async naming.
  - feat: `net11.0` target, which forwards the `Async` and `Task` shims to FSharp.Core 11. FSharp.Core minimum: `netstandard2.0`, `netstandard2.1`, `net6.0` 6.0.4, `net9.0` 9.0.300, `net10.0` 10.0.100, `net11.0` 11.0.101.
  - (net10 and lower TFMs) feat(Async, Task, ValueTask): Shims of `Async.Await`, `Async.StartTaskImmediate`, `Task.startAsyncImmediate` and related functions to align with FSharp.Core >= 11.0.0.
    - The `ValueTask` overloads, the `ValueTask` module, and `Task.ofValueTask` are also on `netstandard2.0`, through `Microsoft.Bcl.AsyncInterfaces`. FSharp.Core 11 has them only on `netstandard2.1` and later.
    - NOTE KNOWN DIFFERENCE(Task): with an already canceled token, `sequential` and `sequentialDo` give `Canceled` and call no factory. On net11, FSharp.Core 11.0.101 calls the factories, because it does not contain dotnet/fsharp#20695. [#384](https://github.com/demystifyfp/FsToolkit.ErrorHandling/issues/384) tracks the FSharp.Core release with the fix.
  - (all TFMs) remove(`Async`): functions shadowing FSharp.Core equivalents: `map`, `bind`, `ignore`
    - Moved to `FsToolkit.ErrorHandling.FSharpCore11AsyncShims.Async`, which is AutoOpen below net11 and on Fable. On net11, FSharp.Core supplies them.
  - (all TFMs) remove(`Task`): functions shadowing FSharp.Core equivalents: `map`, `bind`, `ignore`, `catch`
    - Moved to `FsToolkit.ErrorHandling.FSharpCore11TaskShims.Task`, which is AutoOpen below net11. On net11, FSharp.Core supplies them.
  - (all TFMs) remove(`Result`): functions shadowing FSharp.Core equivalents: `map`, `mapError`, `bind`, `isOk`, `isError`, `defaultWith`, `defaultValue`
    - Moved to `FsToolkit.ErrorHandling.FSharpCore11ResultShims.Result`, which is AutoOpen below net9 and on Fable. On net9 and later, FSharp.Core supplies them.
  - These moves keep source compatibility through `open FsToolkit.ErrorHandling`. They are binary breaks on all TFMs.
- [`Async.Await` and `catch`/`catchWith` consistency](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/373) Credits @bartelink
  - feat(AsyncResult, JobResult, TaskResult): `catchWith`.
    - Same signature as `catch` but aligning with FSharp.Core naming and semantics.
    - NOTE KEY BEHAVIOR: `Task.catchWith` does NOT trap `OperationCanceledException`/`TaskCanceledException` (the outgoing `catch` and `Task.ofCatchTask` functions did, the incoming `Task.catch` and `Task.catchWith` functions do not).
    - NOTE In contrast, `JobResult.catchWith` _can_ yield `Error TaskCanceledException`/`OperationCanceledException` if the underlying computation is canceled. This is consistent with the `Job.catch` semantics.
    - NOTE In contrast, `Async.catch`/`catchWith` **at present** _can_ trap `TaskCanceledException`/`OperationCanceledException` if the underlying computation is canceled, but this is consistent with the incoming `Async.catch`/`Async.catchWith` semantics as they presently stand.
      - NOTE this behavior changes in `6.0.0-beta012` to to follow a [matching change in FSharp.Core 11.0.200](https://github.com/dotnet/fsharp/pull/21030).
  - BREAKING(AsyncOption, AsyncResult, AsyncResultOption, AsyncValidation, CancellableTaskResult, CancellableTaskValidation, CancellableValueTaskOption, ParallelAsyncResult, ParallelAsyncValidation)!:
    - Internal usage of `AwaitTask` switches to `Await`
    - NOTE BEHAVIOR CHANGE: exceptions surfaced in calling code are no longer egregiously wrapped in `AggregateException`, i.e. you can now `try ... with` targeting the actual exception type to handle exceptions from the awaited Task. [#154](https://github.com/demystifyfp/FsToolkit.ErrorHandling/issues/154).
  - Renames:
    - OBSOLETE(Async, Task, Job): `singleton`
        - -> `result`.
    - OBSOLETE(CancellableTaskResult, CancellableTaskValidation, CancellableValueTaskResult): `singleton`
        - -> `ok`.
  - Removals:
      - remove(`Option`)!: functions shadowing FSharp.Core equivalents: `map`, `map2`, `map3`, `bind`
        - Present in all supported FSharp.Core versions and Fable, so no reason for them to be in the library.
    - OBSOLETE(AsyncResult): `ofAsync`
      - -> `Async.map Ok`
      - -> CONSIDER `Async.catch`
      - NOTE semantics did not match those of `TaskResult.ofAsync`
    - OBSOLETE(JobResult): `ofAsync`
      - -> `JobResult.fromAsync`
      - -> CONSIDER `Job.map Ok`
      - NOTE semantics did not match those of `AsyncResult.ofAsync`
    - OBSOLETE(TaskResult): `ofAsync`
      - -> `Task.startAsyncImmediate ct >> Task.catch`
      - OR (if no `CancellationToken` available) -> `Async.StartImmediateAsTask >> Task.catch`
      - NOTE semantics did not match those of `AsyncResult.ofAsync`
      - NOTE semantics did not cover flowing cancellation
    - OBSOLETE(AsyncResult): `ofTask`
      - -> `Async.Await >> Async.catch`.
      - NOTE semantics did not match those of `TaskResult.ofTask`
    - OBSOLETE(TaskResult): `ofTask`
      - -> `Task.map Ok`
      - -> CONSIDER `Task.catch`
      - NOTE semantics did not match those of `AsyncResult.ofTask`
    - OBSOLETE(Async): `AwaitCancellableTaskOption`, `AwaitCancellableTaskResult`, `AwaitCancellableTaskValidation`, `AwaitCancellableValueTaskOption`
      - -> `Async.StartTaskImmediate` has overloads supporting `Task` and `ValueTask`, and flows cancellation correctly.
    - OBSOLETE(AsyncEx): `AwaitCancellableTaskOption`, `AwaitCancellableTaskResult`, `AwaitCancellableValueTaskOption`
      - -> `Async.StartTaskImmediate` has overloads supporting `Task` and `ValueTask`, and flows cancellation correctly.
    - OBSOLETE(AsyncResult): `ofTaskAction`
      - -> `Async.Await >> Async.catch`.
      - NOTE did not exist on `TaskResult` or `JobResult`.
    - OBSOLETE(AsyncResult, JobResult, TaskResult): `XResult.ofResult`
      - -> `X.result`.
    - OBSOLETE(AsyncResult, JobResult, TaskResult): `catch`
      - -> `catchWith`.
      - NOTE BEHAVIOR CHANGE: `Task.catchWith` does NOT trap `OperationCanceledException`/`TaskCanceledException` (the outgoing function did, but this is inconsistent with the FSharp.Core 11 `Task.catch`/`catchWith` semantics).
    - OBSOLETE(TaskResult): `ofCatchTask`
      - -> `Task.catch`.
      - NOTE BEHAVIOR CHANGE: `Task.catch` does NOT trap `OperationCanceledException`/`TaskCanceledException` (the outgoing function did, but this is inconsistent with the FSharp.Core 11 `Task.catch`/`catchWith` semantics).
- [Stragglers from beta003](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/373) Credits @bartelink
  - feat(CancellableTask, CancellableValueTask): `result`
  - feat(CancellableTaskResult, CancellableTaskValidation): `ok`
  - feat(CancellableTaskResult): `error`
  - feat(JobOption): `none`
  - feat(CancellableTaskValidation, Validation): `errors`
  - Renames:
    - OBSOLETE(JobOption): `singleton`
      - -> `some`.

### 6.0.0-beta004 - November 17, 2026

- [Observe DisposeAsync faults and cancellations in task computation expressions](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/385) Credits @TheAngryByrd
    - NOTE BEHAVIOR CHANGE: `use` in `taskResult`, `taskOption`, `taskValueOption`, `taskValidation`, their `background*` variants, and `valueTaskValueOption`, and `for` over `IAsyncEnumerable` in the eight `task*` and `backgroundTask*` builders, now fault or cancel when `DisposeAsync` faults or cancels. The `DisposeAsync` exception replaces the body result. Recompile assemblies that inline these builders.
- [Prioritize Result sources in taskValidation inference](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/380) Credits @dajiaohuang
    - fix(TaskValidation): `let!` and `and!` bind `Task<Result<_, _>>` and `Async<Result<_, _>>` without `FS0041`

### 6.0.0-beta003 - October 12, 2026

- [Consistency cleanups: `req`, `Req`, `bindResult`, `eitherBind`, `eitherMap`, `ok`, `ignore` and related obsoletions](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/376) Credits @bartelink
    - fix: Remove erroneous FSharp.Core xmldoc files from pre-`net9.0` packages
    - feat(Async): `ignore` (coming in FSharp.Core 11)
    - feat(AsyncResult, CancellableTaskResult, CancellableValueTaskResult, TaskResult): Add `eitherMap`
    - OBSOLETE(Result): `valueOr` -> `defaultWith`
    - BREAKING(Task)!: Add `RequiresExplicitTypeArguments` to `ignore` align with FSharp.Core Task/Async
    - Consistency: Req.*, Req.*With, *.req, *.reqFilter, *.bindResult
        - feat(Req): `filter`, `equalTo`, `equal`, `isFalse`, `isTrue`, `some`, `none`, `valueSome`, `valueNone`, `notNull`, `empty`, `notEmpty`, `head`, `check`
        - feat(Req): `filterWith`, `equalToWith`, `equalWith`, `isFalseWith`, `isTrueWith`, `someWith`, `noneWith`, `valueSomeWith`, `valueNoneWith`, `notNullWith`, `emptyWith`, `notEmptyWith`, `headWith`
        - feat(Async, AsyncResult, AsyncResultOption, CancellableTask, CancellableTaskOption, CancellableTaskResult, CancellableValueTask, CancellableValueTaskOption, CancellableValueTaskResult, Job, JobResult, JobResultOption, Task, TaskResult, TaskResultOption, ValueTask, ValueTaskValueOption):
            - `req` function binding any `Req.<x>` function (replaces having to implement infinite `require<X>` and `bindRequire<X>` functions per computation type, and enables any arbitrary `Req` extension to slot in naturally without requiring it to be built in)
            - `reqFilter`: shortcut for `req (Req.filter predicate)`
            - `bindResult` function binding the value to a `Result`-returning function (low level function supporting `req`)
        - OBSOLETE(Result, AsyncResult, TaskResult, JobResult): `require predicate` -> `reqFilter predicate`
        - OBSOLETE(AsyncResult): `require<X>` -> `Async.req Req.<x>`
        - OBSOLETE(JobResult): `require<X>` -> `Job.req Req.<x>`
        - OBSOLETE(Result): `require<X>` -> `Req.<x>`
        - OBSOLETE(TaskResult): `require<X>` -> `Task.req Req.<x>`
        - OBSOLETE(AsyncResult, JobResult, TaskResult): `bindRequire<X>` -> `*Result.req Req.<x>`
    - Consistency: *Option.some/none, *Result.ok/error
        - feat(CancellableValueTaskResult, JobResult): `ok`
        - feat(CancellableValueTaskResult): `error`
        - feat(AsyncResultOption, JobResultOption, ResultOption, TaskResultOption, TaskValueOption, ValueTaskValueOption): `some`
        - feat(AsyncOption, AsyncResultOption, CancellableTaskOption, CancellableValueTaskOption, JobResultOption, ResultOption, TaskOption, TaskResultOption, TaskValueOption, ValueTaskValueOption): `none`
        - OBSOLETE(AsyncResultOption, JobResult, JobResultOption, ResultOption, TaskResultOption): `singleton` -> `some`
        - OBSOLETE(AsyncResultOption, TaskResultOption): `ok` -> `some`
        - OBSOLETE(AsyncResultOption, TaskResultOption): `error` -> `*Result.error`
        - OBSOLETE(TaskValueOption, ValueTaskValueOption): `valueSome` -> `some`
    - Consistency: *.eitherBind
        - feat(AsyncResult, CancellableTaskResult, CancellableValueTaskResult, JobResult, Result, TaskResult): Add `eitherBind`
        - feat(AsyncOption, CancellableTaskOption, CancellableValueTaskOption, JobOption, Option, TaskOption, TaskValueOption, ValueOption, ValueTaskValueOption): Add `eitherBind`
        - OBSOLETE(AsyncOption, CancellableTaskOption, CancellableValueTaskOption, JobOption, TaskOption, TaskValueOption, ValueTaskValueOption)!: `either` -> `eitherBind`/`eitherMap` (Some outgoing signatures were inconsistent with standard `eitherBind`)
        - OBSOLETE(Result, Option, ValueOption): `either` -> `eitherBind`
        - OBSOLETE(AsyncResult, CancellableTaskResult, TaskResult): `foldResult` (-> `eitherBind`)

### 6.0.0-beta002 - September 16, 2026

- [Fix premature task computation expression completion during asynchronous disposal](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/374) Credits @TheAngryByrd

### 6.0.0-beta001 - May 18, 2026

- BREAKING: [Move `ValueTaskValueOption` to the IcedTasks package](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/363) Credits @TheAngryByrd
    - This was misplaced originally as it depends on IcedTasks since it's using valueTasks. If you were using this before, add 
FsToolkit.ErrorHandling.IcedTasks as a dependency.
- [Add `partitionResults` with single-pass implementations for Array, List, and Seq](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/359) Credits @bpe-incom
- [Fix exception handling in task dynamic invocation](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/360) Credits Eugene Auduchinok
- [Improve performance of task applicative helpers, array traversal helpers, option workflows, and list task traversal](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/364) Credits @TheAngryByrd

### 5.2.0 - February 27, 2026

- [Add IAsyncEnumerable support to task computation expressions](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/347) Credits @Copilot
- [Add `valueTaskValueOption` CE for `ValueTask<'T voption>` computation expressions](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/348) Credits @Copilot
- [Add `cancellableValueTaskOption` and `cancellableValueTaskResult` CEs for IcedTasks](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/349) Credits @Copilot
- [Add `Source` overloads to `taskResultOption` CE for interop with `Result`, `TaskResult`, `Option`, `Task`, and `Async`](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/351) Credits @Copilot
- [Add `requireSomeWith` and `requireNoneWith` for lazy error evaluation](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/352) Credits @Copilot
- [Add `TaskResult.ofCatchTask`](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/353) Credits @Copilot
- [Add comprehensive gitbook documentation for all public API surface](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/354) Credits @Copilot

### 5.1.0 - September 26, 2025

- [Adds getOrReraise and tests](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/342) Credits @njlr

### 5.0.1 - July 12, 2025

- Fix [Option.traverseAsync and traverseTask now allow mapping to new types](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/335) (Credits @PaigeM89!)

### 5.0.0 - June 02, 2025
- BREAKING: [Remove Ply and update to FSharp 6](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/248) Credits @TheAngryByrd
- BREAKING: [Remove MergeSources (and!) from some implementations like Result](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/261)  Credits @TheAngryByrd
- BREAKING: [Merge TaskResult into Core library](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/285) Credits @TheAngryByrd 
    - This means FsToolkit.ErrorHandling.TaskResult is no longer a separate package and will not be updated. It is now part of the core library.
- BREAKING: [Rename retn to singleton](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/287) Credits @1eyewonder
- BREAKING: [Rename returnError to error + documentation](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/311) Credits @tw0po1nt
- [Use Microsoft.Bcl.AsyncInterfaces in netstandard2.0 (Allows IAsyncDisposable and IAsyncEnumerable)](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/250) Credits @TheAngryByrd
- [Build against Net8](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/251) Credits @TheAngryByrd
- [Fix Overload Resolution to Align to Computation Expression used](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/252) Credits @TheAngryByrd
- [refactor!: Seq.sequenceResultM returns Array instead of seq](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/255) Credits @bartelink
- [feat(Seq): sequenceResultA](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/255) Credits @bartelink
- [Updated uses of Seq.append](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/290) Credits @1eyewonder
- [Add Option.traverseAsync and Option.sequenceAsync](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/298#event-15827853276) Credits @tw0po1nt 
- [Add Require and Check helper methods](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/295) Credits @PI-Gorbo
- [Add new AsyncOption APIs and document all its other functions; minor fixes to documentation for Option module](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/307) Credits @tw0po1nt
- [F# 9 support and nullness](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/308) Credits @TheAngryByrd
- [Update IcedTasks 0.11.7](https://github.com/demystifyfp/FsToolkit.ErrorHandling/commit/0a4cc7b3c52efcef47dbc653b00d56ab029bbd01) Credits @TheAngryByrd
- [Add TaskValidation module](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/313) Credits @tw0po1nt
- [feat(Seq.traverse/sequence*)!: Yield arrays](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/310) Credits @bartelink
- [Add ParallelAsync CEs](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/318) Credits @njlr
- [Add Option.sequenceAsyncResult and Option.traverseAsyncResult](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/321) Credits @JayWearsSocks
- [Add traversals/sequences for Task and TaskResult in the Option module](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/325) Credits @tw0po1nt
- [Add ok and error helper functions to TaskResultOption and AsyncResultOption modules](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/327) Credits @tw0po1nt
- [Add CancellableTaskOption module and CE + tests and documentation](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/328) Credits @tw0po1nt
- [Remove paket, Enforce nullness on net9.0, remove mocha](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/331) Credits @TheAngryByrd
- [Add TaskValueOption module, operators, and CE + tests and documentation](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/329) Credits @tw0po1nt


### 4.18.0 - October 23, 2024
- [Add Array errorhandling](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/279) Credits @DashieTM

### 4.17.0 - September 23, 2024
- [Adding Seq.traverse & sequence functions](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/277) Credits @1eyewonder

### 4.16.0 - July 15, 2024
- [Add Task.ignore](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/272) Credits @odytrice

### 4.15.3 - July 13, 2024
- [Added XML Comments](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/268) Credits @1eyewonder
- [Fix Using/TryFinally asyncValidation CE](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/271) Credits @1eyewonder

### 4.15.2 - May 05, 2024
- [Fix AsyncValidationCE binding against asyncResult](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/260) Credits @1eyewonder

### 4.15.1 - January 15, 2024
- [Doc updates](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/247) Credits @1eyewonder

### 4.15.0 - January 10, 2024
- [Added Option functions and Added Missing Documentation](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/246) Credits @1eyewonder

### 4.14.0 - January 01, 2024
- [Added AsyncResult and TaskResult Helpers](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/245) Credits @1eyewonder

### 4.13.0 - December 10, 2023
- [Add TaskResult.foldResult](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/242) Credits @Maxumka
- [Add support voption to require function](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/243) Credits Credits @Maxumka

### 4.12.0 - November 27, 2023
- [Add Task/AsyncOption defaultValue and defaultWith](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/238) Credits @sheridanchris

### 4.11.1 - November 23, 2023
- [fix: Add PackageLicenseExpression for /src](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/236) Credits @bartelink
- [Fix netstandard2 package version drift](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/237) Credits @TheAngryByrd

### 4.11.0 - November 11, 2023
- [Added sequence and traverse VOptionM](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/233) Credits @1eyewonder

### 4.10.0 - October 16, 2023
- [Added traverse and sequence functions for Option](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/231) Credits @1eyewonder

### 4.9.0 - July 09, 2023
- [ResultOption Updates](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/221) Credits @1eyewonder

### 4.8.0 - July 06, 2023

- [Added cancellableTaskValidation feature, tests, and documentation](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/217) Credits @1eyewonder

### 4.7.0 - June 21, 2023
- [Added AsyncValidation](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/215) Credits @1eyewonder

### 4.6.0 - April 20, 2023
- [Added bind operator for Validation](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/214) Credits @ratsclub
- [Fable 4.0](https://github.com/demystifyfp/FsToolkit.ErrorHandling/commit/9a8682a95c62ea7761f1346e59f2f0ae63ae4440) Credits @TheAngryByrd

### 4.5.0 - March 26, 2023
- [AsyncResultOption updated to be more useful](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/211) Credits @TheAngryByrd
- [Adds use for IAsyncDisposable to async varieties](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/212) Credits @TheAngryByrd

### 4.4.0 - February 21, 2023
- [Added bind operator for Option](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/210) Credits @ratsclub

### 4.3.0 - January 20, 2023
- [Added Option.ofPair and ValueOption.ofPair](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/208) Credits @AlbertoDePena

### 4.2.1 - December 18, 2022
- [StartAsTask -> StartImmediateAsTask](https://github.com/fsprojects/FSharp.Control.TaskSeq/issues/135) Credits @TheAngryByrd

### 4.2.0 - December 17, 2022
- [Fixes while implementation in resumable codes](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/202) Credits @TheAngryByrd
- [Adds CancellableResultTask functions](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/203) Credits @TheAngryByrd

### 4.1.0 - December 13, 2022
- [Updates IcedTask to 0.5.0 and refactoring of Tasklike CEs](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/200) Credits @TheAngryByrd

### 4.0.0 - November 19, 2022
- BREAKING: [Better alignment with FSharp.Core Result functions](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/199). Credits @TheAngryByrd
- [Adding Option.either and friends](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/198). Credits @TheAngryByrd
- [Fixes for Option.tryParse and tryGetValue](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/197). Credits @TheAngryByrd

### 3.3.1 - November 19, 2022
- [FSharp.Core version warning](https://github.com/demystifyfp/FsToolkit.ErrorHandling/issues/194). Credits @TheAngryByrd
- [List.traverseValidationA and List.sequenceValidationA now preserve the order of errors](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/192). Credits @ursenzler
- [Fixing Fable Build](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/196) Credits @alfonsogarciacaro

### 3.3.0 - November 08, 2022
- [Updates for .NET 7](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/193). Credits @TheAngryByrd

### 3.2.0 - October 31, 2022
- [Add Option.maybe](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/189) Credits [@gdziadkiewicz](https://github.com/gdziadkiewicz)

### 3.1.0 - October 19, 2022
- [Add helper functions for options wrapped in a TaskResult, AsyncResult, and JobResult](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/186) Credits [@sheridanchris](https://github.com/sheridanchris)

### 3.0.1 - October 18, 2022
- [Fixes List.traverseA memory issues](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/185)

### 3.0.0 - October 13, 2022

- [Fixing stackoverflows in large while loops](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/182) Credits [@TheAngryByrd](https://github.com/TheAngryByrd)
- [Moves many functions to inline with InlineIfLambda for performance](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/166) Credits [@TheAngryByrd](https://github.com/TheAngryByrd)
- [Native Tasks for TaskResult, TaskOption, and TaskResultOption](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/169) Credits [@TheAngryByrd](https://github.com/TheAngryByrd)
- [Add explicit type parameters to ignore functions](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/174) Credits [@cmeeren](https://github.com/cmeeren)
- [Adds CancellableTaskResult](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/172) Credits [@TheAngryByrd](https://github.com/TheAngryByrd)
- [Fixes TaskResultCE breaking with a bind in branching such as if](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/177)  Credits [@TheAngryByrd](https://github.com/TheAngryByrd)

### 2.13.0 - January 11, 2022

- [Option/ValueOption.ofNull and bindNull](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/164) Credits [@TheAngryByrd](https://github.com/TheAngryByrd)

### 2.12.0 - January 06, 2022

- [Option/ValueOption.tryGetValue and reduce testing complexity](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/163) Credits [@TheAngryByrd](https://github.com/TheAngryByrd)

### 2.11.1 - December 01, 2021

- [Seq.sequenceResultM returns seq instead of list](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/159) Credits [@TheAngryByrd](https://github.com/TheAngryByrd)

### 2.11.0 - November 24, 2021

- [integrates FsToolkit.ErrorHandling.AsyncSeq into main repository](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/155#issuecomment-978469011) Credits [@njlr](https://github.com/njlr)

### 2.10.0 - November 13, 2021

- [Adds Result.traverseAsync](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/153) Credits [@saerosV](https://github.com/saerosV)

### 2.9.0 - November 09, 2021

- [Adds ValueOption CE](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/131) Credits [@TheAngryByrd](https://github.com/TheAngryByrd)

### 2.8.1 - November 07, 2021

- [Adds README to nuget package](https://github.com/demystifyfp/FsToolkit.ErrorHandling/commit/966b0b60fa6e95dcc196a51531f981cf905555e6) Credits [@TheAngryByrd](https://github.com/TheAngryByrd)

### 2.8.0 - November 07, 2021

- [Fixes to example documentation](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/148) Credits [@njlr](https://github.com/njlr)
- Updates to Fable 3 [#1](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/129) [#2](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/149) Credits [@TheAngryByrd](https://github.com/TheAngryByrd) [@njlr](https://github.com/njlr)
- [Adds Option.ofResult](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/147) Credits [@njlr](https://github.com/njlr)
- [Adds Seq.sequenceResultM](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/146) Credits [@njlr](https://github.com/njlr)
- [Adds Fantomas for formatting](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/151) Credits [@TheAngryByrd](https://github.com/TheAngryByrd)
- [Adds Github Issue and Pull Request templates](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/152) Credits [@TheAngryByrd](https://github.com/TheAngryByrd)

### 2.7.1 - October 19, 2021

- [Canonicalize option type annotations](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/140) Credits [@cmeeren](https://github.com/cmeeren)

### 2.7.0 - August 02, 2021

- [Extra Task, ValueTask, Ply CE sources](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/135) Credits [@kerams](https://github.com/kerams)

### 2.6.0 - July 07, 2021

- [Implements orElse and orElseWith](https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/133) Credits [@TheAngryByrd](https://github.com/TheAngryByrd)

#### 2.5.0 - May 26, 2021

- Added Async, Task and Job overloads for the relevant Option CEs to resolve Credits [@Jmaharman](https://github.com/Jmaharman) - (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/132>)

#### 2.4.0 - May 23, 2021

- Adds defaultError and zipError helpers Credits [@sep2](https://github.com/sep2) - (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/130>)

#### 2.3.0 - May 14, 2021

- Adds Applicative Support to OptionCE. Also adds bindings for Nullable and null objects Credits [@TheAngryByrd](https://github.com/TheAngryByrd) - (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/126>)

#### 2.2.0 - April 21, 2021

- AsyncResult, TaskResult, JobResult error helpers Credits [@meridaio](https://github.com/meridaio) - (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/124>)

#### 2.1.2 - February 27, 2021

- Converts ValidationCE to use Source overloads Credits [@TheAngryByrd](https://github.com/TheAngryByrd) - (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/115>)

#### 2.1.1 - February 26, 2021

- Added Description and License to nuget package Credits [@TheAngryByrd](https://github.com/TheAngryByrd) - (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/114>)

#### 2.1.0 - February 26, 2021

- Performance enhancements for traverseValidationA. Credits [@isaacabraham](https://github.com/isaacabraham) Credits [@TheAngryByrd](https://github.com/TheAngryByrd) - (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/110>) (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/111>) (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/113>)

#### 2.0.0 - November 20, 2020

- Switches TaskResult Library from TaskBuilder to Ply. Credits [Nino Floris](https://github.com/NinoFloris) - (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/97>)
  - This change replaces [TaskBuilder](https://github.com/rspeele/TaskBuilder.fs) with [Ply](https://github.com/crowded/ply).  Ply has better performance characteristics and more in line with how C# handles Task execution.  To convert from TaskBuilder to Ply, replace the namespace of `FSharp.Control.Tasks.V2.ContextInsensitive` with `FSharp.Control.Tasks`. -
  - This also removes the TargetFramework net461 as a build target. Current netstandard2.0 supports net472 fully according to [this chart](https://docs.microsoft.com/en-us/dotnet/standard/net-standard#net-implementation-support). It's recommended to upgrade your application to net472 if possible. If not, older versions of this library, such as 1.4.3, aren't going anywhere and can still be consumed from older TargetFrameworks.
- Switch to use Affine for Task related. Credits [@Swoorup](https://github.com/Swoorup). - (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/107>)

#### 1.4.3 - July 21, 2020

- Adds IF FABLE_COMPILER to any Async.AwaitTask type functions in AsyncResult. Credits [Jimmy Byrd](https://github.com/TheAngryByrd) - (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/93>)

#### 1.4.1 - June 23, 2020 [YANKED]

- Fixes Bindings against outer wrappers like async, task, or job to support complex workflows. Credits [Jimmy Byrd](https://github.com/TheAngryByrd) - (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/87>)

#### 1.4.0 - June 05, 2020

- Adds AsyncOption, TaskOption, JobOption helpers. Credits [Michael-Jorge Gómez Campos](https://github.com/Micha-kun) - (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/82>)

#### 1.3.2 - June 05, 2020

- Uses Source Computation Expression overloads to help with maintainability. Credits [Jimmy Byrd](https://github.com/TheAngryByrd) - (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/83>)

#### 1.3.1 - May 29, 2020

- Improved Stacktraces within computation expressions. Credits [Jimmy Byrd](https://github.com/TheAngryByrd) - (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/81>)

#### 1.3.0 - May 25, 2020

- Adds Applicative Support for FSharp 5.0. Credits [Jimmy Byrd](https://github.com/TheAngryByrd) - (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/75>)
- Reduces required FSharp.Core version to 4.3.4. Credits [Jimmy Byrd](https://github.com/TheAngryByrd) - (<https://github.com/demystifyfp/FsToolkit.ErrorHandling/pull/80>)

#### 1.2.6 - Feb 15, 2020

- Adds Result.valueOr . Credits [Christer van der Meeren](https://github.com/cmeeren).
- Adds Option Computation Expression. Credits [Jimmy Byrd](https://github.com/TheAngryByrd)

#### 1.2.5 - Oct 18, 2019

- Improve result CE overload resolution. Credits [Christer van der Meeren](https://github.com/cmeeren).

#### 1.2.4 - Oct 10, 2019

- Adds `ignore` function. Credits [Cameron Aavik](https://github.com/CameronAavik)

#### 1.2.3 - July 22, 2019

- Adds `requireNotNull` function. Credits [Daniel Bachler](https://github.com/danyx23)

#### 1.2.2 - May 31, 2019

- Adds sequenceAsync, sequenceTask & sequenceJob. Credits [Christer van der Meeren](https://github.com/cmeeren).
- Adds Fable tests. Credits [Jimmy Byrd](https://github.com/TheAngryByrd)

#### 1.2.1 - May 21, 2019

- Adds JobResult. Credits [Jimmy Byrd](https://github.com/TheAngryByrd)

#### 1.1.1 - May 9, 2019

- Fix SourceLinks

#### 1.1.0 - May 4, 2019

- Adds TaskResult. Credits [Jimmy Byrd](https://github.com/TheAngryByrd)
- Adds Symbols in the Pacakge. Credits [Christer van der Meeren](https://github.com/cmeeren).

#### 1.0.0 - April 10, 2019

- Adds AsyncResult and Result CE methods from Cvdm.ErrorHandling. Credits [Jimmy Byrd](https://github.com/TheAngryByrd), [Christer van der Meeren](https://github.com/cmeeren)
- **BREAKING CHANGEs**
  - Namespaces `FsToolkit.ErrorHandling.CE.Result`, `FsToolkit.ErrorHandling.CE.ResultOption`, `FsToolkit.ErrorHandling.CE.AsyncResult`, `FsToolkit.ErrorHandling.CE.AsyncResultOption` renamed to `FsToolkit.ErrorHandling`.
  - Removed `FsToolkit.ErrorHandling.AsyncResultOperators` module. Use `FsToolkit.ErrorHandling.Operator.AsyncResult` module instead.
  - `Result.requireEquals` renamed to `Result.requireEqualTo`
  - `AsyncResult.requireEquals` renamed to `AsyncResult.requireEqualTo`

#### 0.0.14 - January 27, 2019

- add AsyncResult helper functions from Cvdm.ErrorHandling. Credits [@cmeeren](https://github.com/cmeeren)

#### 0.0.13 - January 21, 2019

- add Result helper functions from Cvdm.ErrorHandling. Credits [@cmeeren](https://github.com/cmeeren)

#### 0.0.12 - January 4, 2019

- Add Fable Support

#### 0.0.11 - January 4, 2019

- NuGet Packaging using Dotnet Pack. Credits [@enerqi](www.github.com/enerqi)

#### 0.0.10 - December 30, 2018

- Add Fable support. Credits [@enerqi](www.github.com/enerqi)

#### 0.0.9 - October 5 2018

- Fix error message ordering in List.traverseResultA function.

#### 0.0.8 - October 5 2018

- Remove Statically resolved type constarint on input in tryCreate function.

#### 0.0.7 - October 5 2018

- Add explict type check for Validation map operator.

#### 0.0.6 - October 4 2018

- Move tryCreate function to Result modoule and drop tryCreate2 function.

#### 0.0.5 - September 16 2018

- Remove result option bind overload for result type.

#### 0.0.4 - September 16 2018

- Package Description Fix

#### 0.0.3 - September 8 2018

- Fix F# Core Package Version

#### 0.0.2 - September 8 2018

- Fix Package Description

#### 0.0.1 - September 8 2018

- Initial release
