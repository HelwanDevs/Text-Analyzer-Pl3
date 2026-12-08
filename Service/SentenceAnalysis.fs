// count the number of sentences in a given text.

module Test_Analyzer.Service.SentenceAnalysis

open System

let sentences text =
    if String.IsNullOrWhiteSpace text then
        Seq.empty
    else
        text.Split([| '.'; '!'; '?' |], StringSplitOptions.RemoveEmptyEntries)
        |> Seq.map (fun sent -> sent.Trim())
        |> Seq.filter (fun sent -> sent <> "")

let sentenceCount text =
    sentences text |> Seq.length