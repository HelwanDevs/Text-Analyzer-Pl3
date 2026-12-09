// Number of paragraphs in the text
module Text_Analyzer.Services.ParagraphAnalysis

open System
open System.Text.RegularExpressions
let paragraphCount text =
    if String.IsNullOrWhiteSpace text then
        0
    else
        text.Replace("\r\n", "\n").Replace('\r', '\n')
        |> fun cleanText -> Regex.Split(cleanText, "\n[ \t]*\n+")
        |> Seq.filter (fun paragraph -> paragraph.Trim() <> "")
        |> Seq.length

