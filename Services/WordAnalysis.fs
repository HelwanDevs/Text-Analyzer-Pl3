module Text_Analyzer.Services.WordAnalysis

open System

let words (text: string) : seq<string> =
    text.Split([| ' '; '\n'; '\r'; '\t' |], StringSplitOptions.RemoveEmptyEntries)
    |> Seq.map (fun word ->
        word.Trim('.', ',', '!', '?', ';', ':', '"', '(', ')', '-').ToLower())
    |> Seq.filter (fun word -> word <> "")

let wordCount (text: string) =
    words text |> Seq.length

let wordFrequency (text: string) =
    words text
    |> Seq.countBy id
    |> Seq.sortBy (fun (word, count) -> -count, word)

let topWords (count: int) (text: string) =
    wordFrequency text |> Seq.truncate (max 0 count)
    
let longestWord (text: string) =
    words text
    |> Seq.sortByDescending String.length
    |> Seq.tryHead
    |> Option.defaultValue ""

let shortestWord (text: string) =
    words text
    |> Seq.sortBy String.length
    |> Seq.tryHead
    |> Option.defaultValue ""
