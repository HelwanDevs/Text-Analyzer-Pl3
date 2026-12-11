open System
open System.Windows.Forms
open System.Drawing
open Text_Analyzer.UI.InputPanel
open Text_Analyzer.Services.SentenceAnalysis

[<EntryPoint>]
[<STAThread>]
let main argv =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)

    use form = new Form(
        Text = "Text Analyzer",
        Size = Size(900, 650),
        StartPosition = FormStartPosition.CenterScreen
    )

    let panel = InputPanel(fun text ->
        MessageBox.Show(sprintf "Analyzed text: %s" text) |> ignore
    )

    panel.Dock <- DockStyle.Fill

    form.Controls.Add(panel)

    Application.Run(form)

    0
