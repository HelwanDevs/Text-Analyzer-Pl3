module Text_Analyzer.UI.Components.Button


open System.Drawing
open System.Windows.Forms

open Text_Analyzer.UI.Colors
let Button text w h isPrimary borderSize =
    
    let btn = new Button(
        Text = text,
        Size = Size(w, h)
    )

    btn.FlatStyle <- FlatStyle.Flat
    btn.Cursor <- Cursors.Hand


    btn.Font <- new Font(
        "Segoe UI",
        9.0f,
        if isPrimary then FontStyle.Bold else FontStyle.Regular
    )


    match isPrimary with
    | true -> 
        btn.BackColor <- accentBtnBg
        btn.ForeColor <- accentBtnText
        btn.FlatAppearance.BorderSize <- 0
    | false ->
        btn.BackColor <- cardBg
        btn.ForeColor <- textPrimary
        btn.FlatAppearance.BorderColor <- borderInput
        btn.FlatAppearance.BorderSize <- borderSize

    btn