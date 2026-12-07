open Text_Analyzer.Services.ParagraphAnalysis

[<EntryPoint>]
let main argv =

    let text =
        "This is the first paragraph.\n\nThis is the second paragraph."

    let count = paragraphCount text

    printfn "Number of paragraphs: %d" count

    0