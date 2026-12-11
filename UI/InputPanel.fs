module Text_Analyzer.UI.InputPanel

open System.Windows.Forms
open System.Drawing
open Text_Analyzer.UI.Colors
open Text_Analyzer.UI.Components.CardPanel
open Text_Analyzer.UI.Components.TextBox
open Text_Analyzer.UI.InputActions
open System.IO

let InputPanel onAnalyze = 
    
    let inputCard =
        CardPanel
            1
            4
            cardBg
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


    let inputLabel = new Label(
        Text = "Input Text",
        Font = new Font("Segoe UI", 10.0f, FontStyle.Bold),
        ForeColor = textPrimary,
        Dock = DockStyle.Fill
    )

    inputCard.Controls.Add(inputLabel, 0, 0)

    let editor: RichTextBox = TextBox editorBg textPrimary BorderStyle.None 10.0f
    let editorFrame =
        CardPanel
            1
            1
            editorBg
            (Padding(8))
            (Padding(0, 0, 0, 0))
            BorderStyle.FixedSingle

    editorFrame.Controls.Add(editor, 0, 0)

    inputCard.Controls.Add(editorFrame, 0, 1)


    let charCounter = new Label(
        Text = "0 characters",
        Font = new Font("Segoe UI", 9.0f, FontStyle.Regular),
        ForeColor = textSecondary,
        Dock = DockStyle.Fill,
        Margin = Padding(0, 10, 0, 0)    
    )

    inputCard.Controls.Add(charCounter, 0, 2)


    editor.TextChanged.Add(fun _ ->
        charCounter.Text <- sprintf "%d characters" editor.Text.Length
    )

    let buttonsPanel, analyzeButton, clearButton, loadButton = InputActions

    inputCard.Controls.Add(buttonsPanel, 0, 3)

    analyzeButton.Click.Add(fun _ -> onAnalyze editor.Text)
    clearButton.Click.Add(fun _ -> editor.Clear())
    loadButton.Click.Add(fun _ ->
        use dialog = new OpenFileDialog(
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
            Title = "Load text file",
            CheckFileExists = true,
            Multiselect = false
        )
        
        if dialog.ShowDialog() = DialogResult.OK then
            try
                editor.Text <- File.ReadAllText(dialog.FileName)
            with err ->
                MessageBox.Show(
                    err.Message,
                    "Unable to Load File",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                ) |> ignore
    )

    inputCard
