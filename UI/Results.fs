module Text_Analyzer.UI.Results


open System.Drawing
open System.Windows.Forms

let ResultsTable (columns: string list) =
    let grid = new DataGridView(
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AllowUserToResizeRows = false,
        RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    )

    for col in columns do
        grid.Columns.Add(col, col) |> ignore

    grid