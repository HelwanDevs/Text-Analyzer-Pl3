module Text_Analyzer.Services.ReadabilityAnalysis

open Text_Analyzer.Services.SentenceAnalysis
open Text_Analyzer.Services.WordAnalysis

let avgSentenceLength (text: string) =
    let sentences = sentenceCount text

    match sentences with
    | 0 -> 0.0
    | count -> float (wordCount text) / float count

let readabilityLevel (average: float) =
    match average with
    | value when value <= 0.0 -> "No text"
    | value when value <= 10.0 -> "Very easy"
    | value when value <= 17.0 -> "Easy"
    | value when value <= 25.0 -> "Difficult"
    | _ -> "Very difficult"
