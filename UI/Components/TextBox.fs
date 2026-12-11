module Text_Analyzer.UI.Components.TextBox

open System.Drawing
open System.Windows.Forms



let TextBox bgColor foreColor bordertyle fontSize=
    let textBox = new RichTextBox(
        Dock = DockStyle.Fill,
        BackColor = bgColor,
        ForeColor = foreColor,
        BorderStyle = bordertyle,
        Font = new Font("Segoe UI", fontSize)
    )

    textBox