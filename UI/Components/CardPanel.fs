module Text_Analyzer.UI.Components.CardPanel

open System.Drawing
open System.Windows.Forms



let CardPanel (columns: int) (rows: int) (fillColor: Color) (padding: Padding) (margin: Padding) (borderStyle: BorderStyle) =
    let card = new TableLayoutPanel(
        Dock = DockStyle.Fill,
        ColumnCount = columns,
        RowCount = rows,
        BackColor = fillColor,
        Padding = padding,
        Margin = margin,
        BorderStyle = borderStyle
    )

    card