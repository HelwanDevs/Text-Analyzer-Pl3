module Text_Analyzer.UI.Results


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
        BackgroundColor = cardBg,
        GridColor = borderSubtle,
        BorderStyle = BorderStyle.FixedSingle,
        EnableHeadersVisualStyles = false,
        RowHeadersVisible = false,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AllowUserToResizeRows = false,
        ReadOnly = true,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
        ColumnHeadersHeight = 40
    )

    resultTable.DefaultCellStyle <- new DataGridViewCellStyle(
        BackColor = cardBg,
        ForeColor = textPrimary,
        SelectionBackColor = selectionColor,
        SelectionForeColor = textPrimary,
        Font = new Font("Segoe UI", 9.0f),
        Padding = Padding(12, 0, 0, 0)
    )

    resultTable.ColumnHeadersDefaultCellStyle <- new DataGridViewCellStyle(
        BackColor = tableHeaderBg,
        ForeColor = textPrimary,
        SelectionBackColor = tableHeaderBg,
        Font = new Font("Segoe UI", 9.0f, FontStyle.Bold),
        Padding = Padding(12, 0, 0, 0)
    )

    resultTable.RowTemplate.Height <- 36
    addColumns columns resultTable
    addRows initRows resultTable
    resultTable.Columns.["Value"].DefaultCellStyle.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)

    resultTable

