
// Extract sentences from a given text.

module Text_Analyzer.Services.SentenceAnalysis

open System
open System.Text.RegularExpressions

let private protectAbbreviations text =
    let pattern =
        @"\b(?:Mr|Mrs|Ms|Dr|Prof|Sr|Jr|vs|etc|e\.g|i\.e)\."

    Regex.Replace(
        text,
        pattern,
        MatchEvaluator(fun m -> m.Value.Replace(".", "\uE000")),
        RegexOptions.IgnoreCase
    )

let sentences text =
    if String.IsNullOrWhiteSpace text then
        Seq.empty
    else
        text
        |> protectAbbreviations
        |> fun protectedText ->
            Regex.Split(protectedText, @"[.!?]+(?=\s|$)")
        |> Seq.map (fun sent ->
            sent.Replace("\uE000", ".").Trim()
        )
        |> Seq.filter (fun sent -> sent <> "")

let sentenceCount text =
    sentences text |> Seq.length
