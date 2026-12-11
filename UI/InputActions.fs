module Text_Analyzer.UI.InputActions

open System.Windows.Forms
open Text_Analyzer.UI.Components.Button


let buttonsPanel =
    new FlowLayoutPanel(
        Dock = DockStyle.Fill,
        FlowDirection = FlowDirection.LeftToRight,
        WrapContents = false,
        AutoSize = false
    )
let analyzeButton = Button "Analyze Text  →" 135 38 true 1
let clearButton = Button "Clear" 72 38 false 1
let loadButton = Button "📁  Load File" 135 38 false 1

buttonsPanel.Controls.Add(analyzeButton)
buttonsPanel.Controls.Add(clearButton)
buttonsPanel.Controls.Add(loadButton)

let InputActions = (buttonsPanel, analyzeButton, clearButton, loadButton)