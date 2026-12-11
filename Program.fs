open Text_Analyzer.Services.SentenceAnalysis

open System
open System.Windows.Forms
open System.Drawing
open Text_Analyzer.UI.Results

[<STAThread>]
[<EntryPoint>]
let main argv =

    // let testCases = [
    //     ("Hello. World!", ["Hello"; "World"])
    //     ("Dr. Ahmed arrived.", ["Dr. Ahmed arrived."])
    //     ("Mr. Smith is here. Welcome!", ["Mr. Smith is here"; "Welcome"])
    //     ("What?! Really!", ["What"; "Really"])
    //     ("Wait... What happened?", ["Wait"; "What happened"])
    //     ("The price is 3.14 dollars.", ["The price is 3.14 dollars."])
    //     ("For example, e.g. this works.", ["For example, e.g. this works."])
    //     ("", [])
    //     ("   ", [])
    // ]

    // for input, expected in testCases do

    //     let actual = sentences input |> Seq.toList
    //     let actualCount = sentenceCount input
    //     let expectedCount = List.length expected

    //     printfn "Input: %A" input
    //     printfn "Expected sentences: %A" expected
    //     printfn "Actual sentences:   %A" actual
    //     printfn "Expected count: %d | Actual count: %d" expectedCount actualCount

    //     if actual = expected && actualCount = expectedCount then
    //         printfn "Result: PASS"
    //     else
    //         printfn "Result: FAIL"

    //     printfn "----------------------------------------"
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)

    let form = new Form(
        Text = "Text Analyzer - Results Table Test",
        Size = Size(800, 500),
        StartPosition = FormStartPosition.CenterScreen,
        Padding = Padding(10)
    )

    let columns=[ "Metric"; "Value" ]

    let initRows : obj array list = [
        [| box "Word Count"; box "1" |]
        [| box "Sentence Count"; box "22" |]
        [| box "Paragraph Count"; box "333" |]
    ]

    let table = ResultsTable columns initRows

    form.Controls.Add(table)
    
    Application.Run(form)
    0