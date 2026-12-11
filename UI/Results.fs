module Text_Analyzer.UI.Results


open System.Drawing
open System.Windows.Forms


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




let ResultsTable columns initRows =
    let resultTable = new DataGridView(
        Dock = DockStyle.Fill,
        RowHeadersVisible = false,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AllowUserToResizeRows = false,
        ReadOnly = true,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        ScrollBars = ScrollBars.Vertical
    )

    addColumns columns resultTable
    addRows initRows resultTable

    resultTable

