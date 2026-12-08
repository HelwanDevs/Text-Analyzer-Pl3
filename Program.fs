open Text_Analyzer.Services.ParagraphAnalysis

[<EntryPoint>]
let main argv =

    let testCases = [
        ("Hello world.", 1)
        ("Hello\nWorld", 1)
        ("First.\n\nSecond.", 2)
        ("First.\n\nSecond.\n\nThird.", 3)
        ("", 0)
        ("   ", 0)
        (null, 0)
        ("First.\r\n\r\nSecond.", 2)
        ("First.\rSecond.", 1)
        ("First.\n \t\nSecond.", 2)
        ("\n\nFirst paragraph.\n\n", 1)
    ]

    for input, expected in testCases do
        let actual = paragraphCount input

        printfn "Input: %A" input
        printfn "Expected: %d | Actual: %d" expected actual

        if actual = expected then
            printfn "Result: PASS"
        else
            printfn "Result: FAIL"

        printfn "-----------------------------"

    0