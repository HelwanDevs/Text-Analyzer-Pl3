module Text_Analyzer.UI.InputPanel

open System.Windows.Forms
open System.Drawing
open Text_Analyzer.UI.Colors
open Text_Analyzer.UI.Components.CardPanel
open Text_Analyzer.UI.Components.TextBox
open Text_Analyzer.UI.InputActions
open System.IO

let InputPanel onAnalyze = 
    
    let inputCard = CardPanel 1 4 cardBg
        (Padding(20))
        (Padding(0, 0, 0, 16))
        BorderStyle.FixedSingle

    inputCard.ColumnStyles.Add(
        ColumnStyle(SizeType.Percent, 100.0f)
    ) |> ignore

    inputCard.RowStyles.Add(
        RowStyle(SizeType.Absolute, 30.0f)
    ) |> ignore

    inputCard.RowStyles.Add(
        RowStyle(SizeType.Percent, 100.0f)
    ) |> ignore

    inputCard.RowStyles.Add(
        RowStyle(SizeType.Absolute, 40.0f)
    ) |> ignore

    inputCard.RowStyles.Add(
        RowStyle(SizeType.Absolute, 44.0f)
    ) |> ignore
