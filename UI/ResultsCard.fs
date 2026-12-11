module Text_Analyzer.UI.ResultsCard

open System.Windows.Forms
open Text_Analyzer.UI.Colors
open Text_Analyzer.UI.Results



let ResultsCard () =
    let card = new TableLayoutPanel(
        Dock = DockStyle.Fill,
        ColumnCount = 1,
        RowCount = 2,
        BackColor = cardBg,
        Padding = Padding(20),
        BorderStyle = BorderStyle.FixedSingle
    )

    card.RowStyles.Add(RowStyle(SizeType.Absolute, 30.0f)) |> ignore
    card.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore

    let title = new Label(
        Text = "Analysis Results",
        ForeColor = textPrimary,
        Dock = DockStyle.Fill
    )

    let initRows : obj array list = [
        [| box "Word Count"; box "1" |]
        [| box "Sentence Count"; box "22" |]
        [| box "Paragraph Count"; box "333" |]
    ]
    let columns=[ "Metric"; "Value" ]

    let table = ResultsTable columns initRows

    card.Controls.Add(title, 0, 0)
    card.Controls.Add(table, 0, 1)
    card