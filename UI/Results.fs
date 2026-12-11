module Text_Analyzer.UI.Results


open System.Drawing
open System.Windows.Forms

let Results()=
    let grid = new DataGridView(
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        RowHeadersVisible = false
    )
    grid