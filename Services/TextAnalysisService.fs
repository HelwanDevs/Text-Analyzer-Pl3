module Text_Analyzer.Services.TextAnalysisService

open Text_Analyzer.Services.ParagraphAnalysis
open Text_Analyzer.Services.ReadabilityAnalysis
open Text_Analyzer.Services.SentenceAnalysis
open Text_Analyzer.Services.WordAnalysis

let analyze (text: string) =
    let sourceText = if isNull text then "" else text
    let avgSentenceLength = avgSentenceLength sourceText

    {|
        WordCount = wordCount sourceText
        CharacterCount = sourceText.Length
        SentenceCount = sentenceCount sourceText
        ParagraphCount = paragraphCount sourceText
        LongestWord = longestWord sourceText
        ShortestWord = shortestWord sourceText
        avgSentenceLength = avgSentenceLength
        ReadabilityLevel = readabilityLevel avgSentenceLength
        TopWords = topWords 5 sourceText |> Seq.toList
    |}
