open System
open System.Windows.Forms
open System.Drawing
open Text_Analyzer.UI.InputPanel
open Text_Analyzer.Services.SentenceAnalysis

open System
open System.Windows.Forms
open System.Drawing
open Text_Analyzer.UI.ResultsCard

[<STAThread>]
[<EntryPoint>]
[<STAThread>]
let main argv =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)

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

    let card, updateResults = ResultsCard ()

    form.Controls.Add(card)

    updateResults 142 820 8 4.8 "blablsbakjsasda" "a" 17.8 "meh" [ ("nananan", 12); ("five", 5) ]
    
    Application.Run(form)
    0

//Input Panel Test
    // use form = new Form(
    //     Text = "Text Analyzer",
    //     Size = Size(900, 650),
    //     StartPosition = FormStartPosition.CenterScreen
    // )

    // let panel = InputPanel(fun text ->
    //     MessageBox.Show(sprintf "Analyzed text: %s" text) |> ignore
    // )

    // panel.Dock <- DockStyle.Fill

    // form.Controls.Add(panel)

    // Application.Run(form)

    0
