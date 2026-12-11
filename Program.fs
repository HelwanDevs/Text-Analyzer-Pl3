open Text_Analyzer.Services.SentenceAnalysis

[<EntryPoint>]
let main argv =

    let testCases = [
        ("Hello. World!", ["Hello"; "World"])
        ("Dr. Ahmed arrived.", ["Dr. Ahmed arrived."])
        ("Mr. Smith is here. Welcome!", ["Mr. Smith is here"; "Welcome"])
        ("What?! Really!", ["What"; "Really"])
        ("Wait... What happened?", ["Wait"; "What happened"])
        ("The price is 3.14 dollars.", ["The price is 3.14 dollars."])
        ("For example, e.g. this works.", ["For example, e.g. this works."])
        ("", [])
        ("   ", [])
    ]

    for input, expected in testCases do

        let actual = sentences input |> Seq.toList
        let actualCount = sentenceCount input
        let expectedCount = List.length expected

        printfn "Input: %A" input
        printfn "Expected sentences: %A" expected
        printfn "Actual sentences:   %A" actual
        printfn "Expected count: %d | Actual count: %d" expectedCount actualCount

        if actual = expected && actualCount = expectedCount then
            printfn "Result: PASS"
        else
            printfn "Result: FAIL"

        printfn "----------------------------------------"

    0