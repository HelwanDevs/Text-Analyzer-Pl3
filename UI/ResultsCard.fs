module Text_Analyzer.UI.ResultsCard

open System.Windows.Forms
open Text_Analyzer.UI.Colors
open Text_Analyzer.UI.ResultsTable

open System.Drawing

let ResultsCard () =
    let card =
        new TableLayoutPanel(
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = cardBg,
            Padding = Padding(20),
            Margin = Padding(0),
            BorderStyle = BorderStyle.FixedSingle
        )

    card.RowStyles.Add(RowStyle(SizeType.Absolute, 30.0f)) |> ignore
    card.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore

    card.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 100.0f)) |> ignore

    let title =
        new Label(Text = "Analysis Results", ForeColor = textPrimary, Dock = DockStyle.Fill)

    let initRows: obj array list =
        [
            [| box "Word Count"; box "N/A" |]
            [| box "Characters"; box "N/A" |]
            [| box "Sentence Count"; box "N/A" |]
            [| box "Average Word Length"; box "N/A" |]
            [| box "Longest Word"; box "N/A" |]
            [| box "Shortest Word"; box "N/A" |]
            [| box "Average Sentence Length"; box "N/A" |]
            [| box "Readability"; box "N/A" |]
        ]

    let columns = [ "Metric"; "Value" ]

    let table = ResultsTable columns initRows

    card.Controls.Add(title, 0, 0)
    card.Controls.Add(table, 0, 1)



    let updateResults wordCount charCount sentCount avgWordLen longest shortest avgSentLen readability topWords =
        let values =
            [
                string wordCount
                string charCount
                string sentCount
                sprintf "%.1f" avgWordLen
                (if longest = "" then "N/A" else longest)
                (if shortest = "" then "N/A" else shortest)
                sprintf "%.1f" avgSentLen
                readability
            ]

        values |> List.iteri (fun i v -> table.Rows.[i].Cells.["Value"].Value <- v)

        while table.Rows.Count > values.Length do
            table.Rows.RemoveAt(values.Length)

        for word, count in topWords do
            table.Rows.Add([| box word; box count |]) |> ignore

    card, updateResults
