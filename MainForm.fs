namespace DictionaryApp

open System
open System.Drawing
open System.IO
open System.Windows.Forms
open DictionaryCore

type MainForm() as this =
    inherit Form()

    // Dictionary State
    let mutable currentDictionary: Dictionary = DictionaryCore.sampleDictionary
    let defaultFilePath: string = DictionaryCore.defaultFilePath

    // Header Controls
    let pnlHeader = new Panel()
    let lblHeaderTitle = new Label()

    // Search Controls
    let pnlSearch = new Panel()
    let txtSearch = new TextBox()
    let btnSearch = new Button()
    let btnResetSearch = new Button()

    // Main Controls
    let splitMain = new SplitContainer()
    let gridWords = new DataGridView()

    // Status Bar
    let statusStrip = new StatusStrip()
    let statusWordsCount = new ToolStripStatusLabel()
    let statusSpacer = new ToolStripStatusLabel()
    let statusMessage = new ToolStripStatusLabel()

    // Refresh Grid Function
    let refreshGrid (items: (string * string) list) =
        gridWords.Rows.Clear()

        for (word, definition) in items do
            gridWords.Rows.Add(word, definition) |> ignore

        statusWordsCount.Text <- sprintf "Words: %d" items.Length

    // Set Status Function
    let setStatus (msg: string) (isError: bool) =
        statusMessage.Text <- msg
        statusMessage.ForeColor <-
            if isError then Color.Crimson
            else Color.DarkGreen

    do
        // Main Form
        this.Text <- "Digital Dictionary (F#)"
        this.Size <- Size(980, 650)
        this.MinimumSize <- Size(760, 500)
        this.StartPosition <- FormStartPosition.CenterScreen
        this.BackColor <- Color.White
        this.Font <- new Font("Segoe UI", 9.0f)

        // Header
        pnlHeader.Dock <- DockStyle.Top
        pnlHeader.Height <- 70
        pnlHeader.BackColor <- Color.FromArgb(24, 39, 70)
        pnlHeader.Padding <- Padding(22, 0, 12, 0)

        lblHeaderTitle.Dock <- DockStyle.Fill
        lblHeaderTitle.Text <- "DIGITAL DICTIONARY"
        lblHeaderTitle.TextAlign <- ContentAlignment.MiddleLeft
        lblHeaderTitle.ForeColor <- Color.White
        lblHeaderTitle.Font <- new Font("Segoe UI", 17.0f, FontStyle.Bold)

        pnlHeader.Controls.Add(lblHeaderTitle)

        // Search Panel
        pnlSearch.Dock <- DockStyle.Top
        pnlSearch.Height <- 62
        pnlSearch.BackColor <- Color.FromArgb(242, 245, 250)
        pnlSearch.Padding <- Padding(16, 12, 16, 12)

        txtSearch.Location <- Point(16, 14)
        txtSearch.Size <- Size(470, 32)
        txtSearch.Anchor <- AnchorStyles.Left ||| AnchorStyles.Top ||| AnchorStyles.Right
        txtSearch.Font <- new Font("Segoe UI", 10.0f)
        txtSearch.PlaceholderText <- "Search for a word..."

        btnSearch.Location <- Point(500, 13)
        btnSearch.Size <- Size(100, 34)
        btnSearch.Text <- "Search"
        btnSearch.FlatStyle <- FlatStyle.Flat
        btnSearch.FlatAppearance.BorderSize <- 0
        btnSearch.BackColor <- Color.FromArgb(42, 92, 170)
        btnSearch.ForeColor <- Color.White
        btnSearch.Font <- new Font("Segoe UI", 9.5f, FontStyle.Bold)
        btnSearch.Anchor <- AnchorStyles.Top ||| AnchorStyles.Right

        btnResetSearch.Location <- Point(610, 13)
        btnResetSearch.Size <- Size(90, 34)
        btnResetSearch.Text <- "Reset"
        btnResetSearch.FlatStyle <- FlatStyle.Flat
        btnResetSearch.FlatAppearance.BorderSize <- 0
        btnResetSearch.BackColor <- Color.FromArgb(220, 226, 235)
        btnResetSearch.ForeColor <- Color.FromArgb(35, 48, 70)
        btnResetSearch.Font <- new Font("Segoe UI", 9.5f, FontStyle.Bold)
        btnResetSearch.Anchor <- AnchorStyles.Top ||| AnchorStyles.Right

        pnlSearch.Controls.Add(txtSearch)
        pnlSearch.Controls.Add(btnSearch)
        pnlSearch.Controls.Add(btnResetSearch)

        // Split Container
        splitMain.Dock <- DockStyle.Fill
        splitMain.Orientation <- Orientation.Vertical
        splitMain.Size <- Size(960, 470)
        splitMain.SplitterWidth <- 5
        splitMain.Panel1MinSize <- 300
        splitMain.Panel2MinSize <- 250
        splitMain.SplitterDistance <- 470

        // DataGridView
        gridWords.Dock <- DockStyle.Fill
        gridWords.ReadOnly <- true
        gridWords.SelectionMode <- DataGridViewSelectionMode.FullRowSelect
        gridWords.MultiSelect <- false
        gridWords.AllowUserToAddRows <- false
        gridWords.AllowUserToDeleteRows <- false
        gridWords.RowHeadersVisible <- false
        gridWords.AutoSizeColumnsMode <- DataGridViewAutoSizeColumnsMode.Fill
        gridWords.BackgroundColor <- Color.White
        gridWords.BorderStyle <- BorderStyle.None
        gridWords.EnableHeadersVisualStyles <- false

        gridWords.ColumnHeadersDefaultCellStyle.BackColor <-
            Color.FromArgb(230, 236, 245)

        gridWords.ColumnHeadersDefaultCellStyle.ForeColor <-
            Color.FromArgb(30, 45, 70)

        gridWords.ColumnHeadersDefaultCellStyle.Font <-
            new Font("Segoe UI", 9.5f, FontStyle.Bold)

        gridWords.DefaultCellStyle.Font <-
            new Font("Segoe UI", 9.5f)

        gridWords.DefaultCellStyle.SelectionBackColor <-
            Color.FromArgb(215, 229, 250)

        gridWords.DefaultCellStyle.SelectionForeColor <-
            Color.FromArgb(25, 40, 65)

        // Word Column
        let wordColumn = new DataGridViewTextBoxColumn()
        wordColumn.Name <- "ColWord"
        wordColumn.HeaderText <- "Word"
        wordColumn.FillWeight <- 35.0f

        // Definition Column
        let definitionColumn = new DataGridViewTextBoxColumn()
        definitionColumn.Name <- "ColDef"
        definitionColumn.HeaderText <- "Definition"
        definitionColumn.FillWeight <- 65.0f

        gridWords.Columns.Add(wordColumn) |> ignore
        gridWords.Columns.Add(definitionColumn) |> ignore

        splitMain.Panel1.Controls.Add(gridWords)

        // Status Strip
        statusStrip.Dock <- DockStyle.Bottom
        statusStrip.SizingGrip <- false
        statusStrip.BackColor <- Color.FromArgb(242, 245, 250)

        statusWordsCount.Text <- "Words: 0"
        statusSpacer.Spring <- true
        statusMessage.Text <- "Ready"
        statusMessage.ForeColor <- Color.DarkGreen

        statusStrip.Items.Add(statusWordsCount) |> ignore
        statusStrip.Items.Add(statusSpacer) |> ignore
        statusStrip.Items.Add(statusMessage) |> ignore

        // Add Controls
        this.Controls.Add(splitMain)
        this.Controls.Add(statusStrip)
        this.Controls.Add(pnlSearch)
        this.Controls.Add(pnlHeader)

        // Member 6: Right Editor Panel Controls & clearInputs

        // Member 6: Search & Selection Event Handlers

        // Member 7: CRUD & JSON Event Handlers

        // Initial Data
        refreshGrid (currentDictionary |> Map.toList)

        setStatus
            (sprintf "Ready. Data file: %s" (Path.GetFileName(defaultFilePath)))
            false

    // Public Members
    member _.CurrentDictionary
        with get () = currentDictionary
        and set value = currentDictionary <- value

    member _.DefaultFilePath = defaultFilePath

    member _.RefreshGrid(items: (string * string) list) =
        refreshGrid items

    member _.SetStatus(msg: string, isError: bool) =
        setStatus msg isError