module Text_Analyzer.UI.ResultsTable


open System.Drawing
open System.Windows.Forms
open Text_Analyzer.UI.Colors


let rec addRows (rows: obj array list) (table: DataGridView) =
    match rows with
    | [] -> ()
    | row :: rest ->
        table.Rows.Add(row) |> ignore
        addRows rest table



let rec addColumns columns (table: DataGridView) =
    match columns with
    | [] -> ()
    | name :: rest ->
        table.Columns.Add(new DataGridViewTextBoxColumn(
            Name = name,
            HeaderText = name,
            SortMode = DataGridViewColumnSortMode.NotSortable
        )) |> ignore
        addColumns rest table




let ResultsTable (columns: string list) (initRows: obj array list) =
    let resultTable = new DataGridView(
        Dock = DockStyle.Fill,
        Margin = Padding(0),
        BackgroundColor = cardBg,
        GridColor = borderSubtle,
        BorderStyle = BorderStyle.FixedSingle,
        CellBorderStyle = DataGridViewCellBorderStyle.Single,
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
        EnableHeadersVisualStyles = false,
        RowHeadersVisible = false,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AllowUserToResizeRows = false,
        ReadOnly = true,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        ScrollBars = ScrollBars.Vertical,
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
        ColumnHeadersHeight = 40,
        DefaultCellStyle = new DataGridViewCellStyle(
            BackColor = cardBg,
            ForeColor = textPrimary,
            SelectionBackColor = selectionColor,
            SelectionForeColor = textPrimary,
            Font = new Font("Segoe UI", 9.0f),
            Padding = Padding(14, 0, 0, 0)
        ),
        ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle(
            BackColor = tableHeaderBg,
            ForeColor = textPrimary,
            SelectionBackColor = tableHeaderBg,
            SelectionForeColor = textPrimary,
            Font = new Font("Segoe UI", 9.0f, FontStyle.Bold),
            Padding = Padding(14, 0, 0, 0)
        )
    )

    resultTable.RowTemplate.Height <- 36
    addColumns columns resultTable
    addRows initRows resultTable
    resultTable.Columns.["Value"].DefaultCellStyle.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)

    resultTable

