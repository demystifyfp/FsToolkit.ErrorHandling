module AsyncResultOptionCETests

#if FABLE_COMPILER_PYTHON || FABLE_COMPILER_JAVASCRIPT
open Fable.Pyxpecto
#endif
#if !FABLE_COMPILER
open Expecto
#endif

open FsToolkit.ErrorHandling
open TestHelpers
open System.Threading.Tasks

let inline OkSome (value: 'a) = Ok(Some(value))
let inline OkNone _ = Ok(None)

let ``AsyncResultOptionCE return Tests`` =
    testList "AsyncResultOptionCE  Tests" [
        testCaseAsync "Return string"
        <| async {
            let data = "Foo"
            let! actual = asyncResultOption { return data }
            Expect.equal actual (OkSome data) "Should be ok"
        }
    ]


let ``AsyncResultOptionCE return! Tests`` =
    testList "AsyncResultOptionCE return! Tests" [
        testCaseAsync "Return Ok Result"
        <| async {
            let innerData = "Foo"
            let data = Ok innerData
            let! actual = asyncResultOption { return! data }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }
        testCaseAsync "Return Ok Choice"
        <| async {
            let innerData = "Foo"
            let data = Choice1Of2 innerData
            let! actual = asyncResultOption { return! data }
            Expect.equal actual (OkSome innerData) "Should be ok"
        }
        testCaseAsync "Return Some"
        <| async {
            let innerData = "Foo"
            let data = Some innerData
            let! actual = asyncResultOption { return! data }
            Expect.equal actual (OkSome innerData) "Should be ok"
        }

        testCaseAsync "Return Ok AsyncResultOption"
        <| async {
            let innerData = "Foo"
            let data = AsyncResultOption.some innerData
            let! actual = asyncResultOption { return! data }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }

        testCaseAsync "Return Ok AsyncResult"
        <| async {
            let innerData = "Foo"
            let data = AsyncResult.ok innerData
            let! actual = asyncResultOption { return! data }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }
        testCaseAsync "Return Ok AsyncOption"
        <| async {
            let innerData = "Foo"
            let data = AsyncOption.some innerData
            let! actual = asyncResultOption { return! data }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }
        testCaseAsync "Return Async"
        <| async {
            let innerData = "Foo"
            let! actual = asyncResultOption { return! Async.result innerData }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }
#if !FABLE_COMPILER

        testCaseAsync "Return Some TaskResultOption"
        <| async {
            let innerData = "Foo"
            let data = TaskResultOption.some innerData
            let! actual = asyncResultOption { return! data }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }

        testCaseAsync "Return Ok TaskResult"
        <| async {
            let innerData = "Foo"
            let data = TaskResult.ok innerData
            let! actual = asyncResultOption { return! data }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }
        testCaseAsync "Return Some TaskOption"
        <| async {
            let innerData = "Foo"
            let data = TaskOption.some innerData
            let! actual = asyncResultOption { return! data }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }
        testCaseAsync "Return Task<'T>"
        <| async {
            let innerData = "Foo"
            let! actual = asyncResultOption { return! Task.result innerData }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }
        testCaseAsync "Return Task"
        <| async {
            let innerData = ()
            let data: Task = Task.result innerData
            let! actual = asyncResultOption { return! data }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }
#endif
    ]


let ``AsyncResultOptionCE bind Tests`` =
    testList "AsyncResultOptionCE bind Tests" [
        testCaseAsync "Bind Ok Result.Ok"
        <| async {
            let innerData = "Foo"
            let data = Result.Ok innerData

            let! actual =
                asyncResultOption {
                    let! data = data
                    return data
                }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }
        testCaseAsync "Bind Ok Result.Error"
        <| async {
            let innerData = "Foo"
            let data = Result.Error innerData

            let! actual =
                asyncResultOption {
                    let! data = data
                    return data
                }

            Expect.equal actual (Error innerData) "Should be ok"
        }
        testCaseAsync "Bind Ok Choice1Of2"
        <| async {
            let innerData = "Foo"
            let data = Choice1Of2 innerData

            let! actual =
                asyncResultOption {
                    let! data = data
                    return data
                }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }

        testCaseAsync "Bind Ok Choice2Of2"
        <| async {
            let innerData = "Foo"
            let data = Choice2Of2 innerData

            let! actual =
                asyncResultOption {
                    let! data = data
                    return data
                }

            Expect.equal actual (Error innerData) "Should be ok"
        }

        testCaseAsync "Bind Option.None"
        <| async {
            let innerData = "Foo"
            let data = None

            let! actual =
                asyncResultOption {
                    let! data = data
                    return data
                }

            Expect.equal actual (OkNone innerData) "Should be ok"
        }


        testCaseAsync "Bind Option.Some"
        <| async {
            let innerData = "Foo"
            let data = Some innerData

            let! actual =
                asyncResultOption {
                    let! data = data
                    return data
                }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }

        testCaseAsync "Bind Ok AsyncResult"
        <| async {
            let innerData = "Foo"

            let data =
                Result.Ok innerData
                |> Async.result

            let! actual =
                asyncResultOption {
                    let! data = data
                    return data
                }

            let! data = data
            Expect.equal actual (OkSome innerData) "Should be ok"
        }

        testCaseAsync "Bind Ok AsyncOption"
        <| async {
            let innerData = "Foo"

            let data =
                Some innerData
                |> Async.result

            let! actual =
                asyncResultOption {
                    let! data = data
                    return data
                }

            let! data = data
            Expect.equal actual (OkSome innerData) "Should be ok"
        }

        testCaseAsync "Bind Ok AsyncResultOption"
        <| async {
            let innerData = "Foo"

            let data = AsyncResultOption.some innerData

            let! actual =
                asyncResultOption {
                    let! data = data
                    return data
                }

            let! data = data
            Expect.equal actual (OkSome innerData) "Should be ok"
        }

        testCaseAsync "Bind Async"
        <| async {
            let innerData = "Foo"
            let d = Async.result innerData

            let! actual =
                asyncResultOption {
                    let! data = d
                    return data
                }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }


#if !FABLE_COMPILER
        testCaseAsync "Bind Ok TaskResult"
        <| async {
            let innerData = "Foo"

            let data =
                Result.Ok innerData
                |> Task.FromResult

            let! actual =
                asyncResultOption {
                    let! data = data
                    return data
                }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }

        testCaseAsync "Bind Ok TaskOption"
        <| async {
            let innerData = "Foo"

            let data = TaskOption.some innerData

            let! actual =
                asyncResultOption {
                    let! data = data
                    return data
                }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }


        testCaseAsync "Bind Ok TaskResultOption"
        <| async {
            let innerData = "Foo"

            let data = TaskResultOption.some innerData

            let! actual =
                asyncResultOption {
                    let! data = data
                    return data
                }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }

        testCaseAsync "Bind Task Generic"
        <| async {
            let innerData = "Foo"

            let! actual =
                asyncResultOption {
                    let! data = Task.result innerData
                    return data
                }

            Expect.equal actual (OkSome innerData) "Should be ok"
        }
        testCaseAsync "Bind Task"
        <| async {
            let innerData = "Foo"
            let! actual = asyncResultOption { do! Task.result innerData :> Task }

            Expect.equal actual (OkSome()) "Should be ok"
        }
#endif
    ]


let ``AsyncResultOptionCE combine/zero/delay/run Tests`` =
    testList "AsyncResultOptionCE combine/zero/delay/run Tests" [
        testCaseAsync "Zero/Combine/Delay/Run"
        <| async {
            let data = 42

            let! actual =
                asyncResultOption {
                    let result = data

                    if true then
                        ()

                    return result
                }

            Expect.equal actual (OkSome data) "Should be ok"
        }
    ]

let ``AsyncResultOptionCE try Tests`` =
    testList "AsyncResultOptionCE try Tests" [
        testCaseAsync "Try With"
        <| async {
            let data = 42

            let! actual =
                asyncResultOption {
                    let data = data

                    try
                        ()
                    with _ ->
                        ()

                    return data
                }

            Expect.equal actual (OkSome data) "Should be ok"
        }
        testCaseAsync "Try Finally"
        <| async {
            let data = 42

            let! actual =
                asyncResultOption {
                    let data = data

                    try
                        ()
                    finally
                        ()

                    return data
                }

            Expect.equal actual (OkSome data) "Should be ok"
        }
    ]


let ``AsyncResultOptionCE using Tests`` =
    testList "AsyncResultOptionCE using Tests" [
#if !FABLE_COMPILER
        testCaseAsync "use disposes asyncdisposable when the body throws synchronously"
        <| async {
            let mutable isDisposed = false

            let! actual =
                (asyncResultOption {
                    use _d =
                        TestHelpers.makeAsyncDisposable (fun () ->
                            isDisposed <- true
                            ValueTask()
                        )

                    failwith "boom"
                    return 42
                }
                : Async<Result<int option, string>>)
                |> Async.Catch

            Expect.isTrue actual.IsChoice2Of2 "Should throw"
            Expect.isTrue isDisposed "Should be disposed"
        }
#endif

        testCaseAsync "use normal disposable"
        <| async {
            let data = 42
            let mutable isFinished = false


            let! actual =
                asyncResultOption {
                    use d = TestHelpers.makeDisposable (fun () -> isFinished <- true)
                    return data
                }

            Expect.equal actual (OkSome data) "Should be ok"
            Expect.isTrue isFinished "Expected disposable to be disposed"
        }

        testCaseAsync "disposable not disposed too early"
        <| async {
            let mutable disposed = false
            let mutable finished = false
            let f1 _ = AsyncResult.ok 42

            let! actual =
                asyncResultOption {
                    use d =
                        makeDisposable (fun () ->
                            disposed <- true

                            if not finished then
                                failwith "Should not be disposed too early"
                        )

                    let! data = f1 d
                    finished <- true
                    return data
                }

            Expect.equal actual (Ok(Some 42)) "Should be ok"
            Expect.isTrue disposed "Should be disposed"
        }
#if !FABLE_COMPILER
        testCaseAsync "use sync asyncdisposable"
        <| async {
            let data = 42
            let mutable isFinished = false

            let! actual =
                asyncResultOption {
                    use d =
                        makeAsyncDisposable (
                            (fun () ->
                                isFinished <- true
                                ValueTask()
                            )
                        )

                    return data
                }

            Expect.equal actual (OkSome data) "Should be ok"
            Expect.isTrue isFinished ""
        }
        testCaseAsync "use async asyncdisposable"
        <| async {
            let data = 42
            let mutable isFinished = false

            let! actual =
                asyncResultOption {
                    use d =
                        makeAsyncDisposable (fun () ->
                            task {
                                do! Task.Yield()
                                isFinished <- true
                            }
                            :> Task
                            |> ValueTask
                        )

                    return data
                }

            Expect.equal actual (OkSome data) "Should be ok"
            Expect.isTrue isFinished "Expected disposable to be disposed"
        }
        TestHelpers.asyncBuilderDisposalSucceedsTests
            "use asyncdisposable reads the DisposeAsync result"
            (fun resource ->
                asyncResultOption {
                    use _ = resource
                    return 42
                }
            )
#endif

        testCaseAsync "use! normal wrapped disposable"
        <| async {
            let data = 42
            let mutable isFinished = false

            let! actual =
                asyncResultOption {
                    use! d =
                        makeDisposable (fun () -> isFinished <- true)
                        |> Result.Ok

                    return data
                }

            Expect.equal actual (OkSome data) "Should be ok"
            Expect.isTrue isFinished "Expected disposable to be disposed"
        }
#if !FABLE_COMPILER
        // Fable can't handle null disposables you get
        // TypeError: Cannot read property 'Dispose' of null
        testCaseAsync "use null disposable"
        <| async {
            let data = 42

            let! actual =
                asyncResultOption {
                    use d = null
                    return data
                }

            Expect.equal actual (OkSome data) "Should be ok"
        }
#endif
    ]


let ``AsyncResultOptionCE loop Tests`` =
    testList "AsyncResultOptionCE loop Tests" [
        testCaseAsync "while"
        <| async {
            let data = 42
            let mutable index = 0

            let! actual =
                asyncResultOption {
                    while index < 10 do
                        index <- index + 1

                    return data
                }

            Expect.equal actual (OkSome data) "Should be ok"
        }
        yield! [
            let maxIndices = [
                10
                1000000
            ]

            for maxIndex in maxIndices do
                testCaseAsync
                <| sprintf "While - %i" maxIndex
                <| async {
                    let data = 42
                    let mutable index = 0

                    let! actual =
                        asyncResultOption {
                            while index < maxIndex do
                                index <- index + 1

                            return data
                        }

                    Expect.equal index maxIndex "Index should reach maxIndex"
                    Expect.equal actual (OkSome data) "Should be ok"
                }
        ]

        testCaseAsync "while fail"
        <| async {

            let mutable loopCount = 0
            let mutable wasCalled = false

            let sideEffect () =
                wasCalled <- true
                "ok"

            let expected = Error "NOPE"

            let data = [
                Ok "42"
                Ok "1024"
                expected
                Ok "1M"
                Ok "1M"
                Ok "1M"
            ]

            let! actual =
                asyncResultOption {
                    while loopCount < data.Length do
                        let! x = data[loopCount]

                        loopCount <-
                            loopCount
                            + 1

                    return sideEffect ()
                }

            Expect.equal loopCount 2 "Should only loop twice"
            Expect.equal actual expected "Should be an error"
            Expect.isFalse wasCalled "No additional side effects should occur"
        }

        testCaseAsync "for in"
        <| async {
            let data = 42

            let! actual =
                asyncResultOption {
                    for i in [ 1..10 ] do
                        ()

                    return data
                }

            Expect.equal actual (OkSome data) "Should be ok"
        }
        testCaseAsync "for to"
        <| async {
            let data = 42

            let! actual =
                asyncResultOption {
                    for i = 1 to 10 do
                        ()

                    return data
                }

            Expect.equal actual (OkSome data) "Should be ok"
        }
        testCaseAsync "for in fail"
        <| async {
            let mutable loopCount = 0
            let expected = Error "error"

            let data = [
                Ok "42"
                Ok "1024"
                expected
                Ok "1M"
            ]

            let! actual =
                asyncResultOption {
                    for i in data do
                        let! x = i

                        loopCount <-
                            loopCount
                            + 1

                        ()

                    return "ok"
                }

            Expect.equal 2 loopCount "Should only loop twice"
            Expect.equal actual expected "Should be and error"
        }
    ]


let ``AsyncResultOptionCE inference checks`` =
    testList "AsyncResultOptionCE Inference checks" [
        testCase "Inference checks"
        <| fun () ->
            // Compilation is success
            let f res = asyncResultOption { return! res }

            f (AsyncResultOption.some ())
            |> ignore
    ]


let allTests =
    testList "AsyncResultCETests" [
        ``AsyncResultOptionCE return Tests``
        ``AsyncResultOptionCE return! Tests``
        ``AsyncResultOptionCE bind Tests``
        ``AsyncResultOptionCE combine/zero/delay/run Tests``
        ``AsyncResultOptionCE try Tests``
        ``AsyncResultOptionCE using Tests``
        ``AsyncResultOptionCE loop Tests``
        ``AsyncResultOptionCE inference checks``
    ]
