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
    let tblSearch = new TableLayoutPanel()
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

    // Right Editor Panel Controls
    let pnlRight = new Panel()
    let tblRight = new TableLayoutPanel()
    let tblActions = new TableLayoutPanel()
    let tblFileButtons = new TableLayoutPanel()
    let lblWord = new Label()
    let txtWord = new TextBox()
    let lblDefinition = new Label()
    let txtDefinition = new TextBox()
    let btnAdd = new Button()
    let btnUpdate = new Button()
    let btnDelete = new Button()
    let btnClear = new Button()
    let grpFile = new GroupBox()
    let btnSaveJson = new Button()
    let btnLoadJson = new Button()
    let btnSampleData = new Button()

    // Clear Editor Inputs Function
    let clearInputs () =
        gridWords.ClearSelection()
        txtWord.Clear()
        txtDefinition.Clear()
        txtWord.Focus() |> ignore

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

        tblSearch.Dock <- DockStyle.Fill
        tblSearch.ColumnCount <- 3
        tblSearch.RowCount <- 1
        tblSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
        tblSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110.0f)) |> ignore
        tblSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100.0f)) |> ignore
        tblSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore
        tblSearch.Margin <- Padding(0)

        txtSearch.Dock <- DockStyle.Fill
        txtSearch.Margin <- Padding(0, 4, 10, 0)
        txtSearch.Font <- new Font("Segoe UI", 10.0f)
        txtSearch.PlaceholderText <- "Search for a word..."

        btnSearch.Dock <- DockStyle.Fill
        btnSearch.Margin <- Padding(0, 1, 10, 1)
        btnSearch.Text <- "Search"
        btnSearch.FlatStyle <- FlatStyle.Flat
        btnSearch.FlatAppearance.BorderSize <- 0
        btnSearch.BackColor <- Color.FromArgb(42, 92, 170)
        btnSearch.ForeColor <- Color.White
        btnSearch.Font <- new Font("Segoe UI", 9.5f, FontStyle.Bold)

        btnResetSearch.Dock <- DockStyle.Fill
        btnResetSearch.Margin <- Padding(0, 1, 0, 1)
        btnResetSearch.Text <- "Reset"
        btnResetSearch.FlatStyle <- FlatStyle.Flat
        btnResetSearch.FlatAppearance.BorderSize <- 0
        btnResetSearch.BackColor <- Color.FromArgb(220, 226, 235)
        btnResetSearch.ForeColor <- Color.FromArgb(35, 48, 70)
        btnResetSearch.Font <- new Font("Segoe UI", 9.5f, FontStyle.Bold)

        tblSearch.Controls.Add(txtSearch, 0, 0)
        tblSearch.Controls.Add(btnSearch, 1, 0)
        tblSearch.Controls.Add(btnResetSearch, 2, 0)
        pnlSearch.Controls.Add(tblSearch)

        // Split Container
        splitMain.Dock <- DockStyle.Fill
        splitMain.Orientation <- Orientation.Vertical
        splitMain.FixedPanel <- FixedPanel.Panel2
        splitMain.Size <- Size(960, 470)
        splitMain.SplitterWidth <- 5
        splitMain.Panel1MinSize <- 300
        splitMain.Panel2MinSize <- 336
        splitMain.SplitterDistance <- 580

        // DataGridView
        gridWords.Dock <- DockStyle.Fill
        gridWords.ReadOnly <- true
        gridWords.SelectionMode <- DataGridViewSelectionMode.FullRowSelect
        gridWords.MultiSelect <- false
        gridWords.AllowUserToAddRows <- false
        gridWords.AllowUserToDeleteRows <- false
        gridWords.RowHeadersVisible <- false
        gridWords.AutoSizeColumnsMode <- DataGridViewAutoSizeColumnsMode.Fill
        gridWords.AutoSizeRowsMode <- DataGridViewAutoSizeRowsMode.DisplayedCells
        gridWords.ColumnHeadersHeight <- 34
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

        gridWords.DefaultCellStyle.WrapMode <- DataGridViewTriState.True
        gridWords.DefaultCellStyle.Padding <- Padding(4, 5, 4, 5)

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

        // Right Editor Panel
        pnlRight.Dock <- DockStyle.Fill
        pnlRight.AutoScroll <- true
        pnlRight.BackColor <- Color.FromArgb(248, 250, 253)
        pnlRight.Padding <- Padding(16)

        tblRight.Dock <- DockStyle.Top
        tblRight.AutoSize <- true
        tblRight.AutoSizeMode <- AutoSizeMode.GrowAndShrink
        tblRight.ColumnCount <- 1
        tblRight.RowCount <- 6
        tblRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
        tblRight.RowStyles.Add(new RowStyle(SizeType.AutoSize)) |> ignore
        tblRight.RowStyles.Add(new RowStyle(SizeType.AutoSize)) |> ignore
        tblRight.RowStyles.Add(new RowStyle(SizeType.AutoSize)) |> ignore
        tblRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 112.0f)) |> ignore
        tblRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 92.0f)) |> ignore
        tblRight.RowStyles.Add(new RowStyle(SizeType.AutoSize)) |> ignore

        lblWord.AutoSize <- true
        lblWord.Margin <- Padding(0, 0, 0, 4)
        lblWord.Text <- "Word"
        lblWord.ForeColor <- Color.FromArgb(35, 48, 70)
        lblWord.Font <- new Font("Segoe UI", 9.5f, FontStyle.Bold)

        txtWord.Dock <- DockStyle.Fill
        txtWord.Margin <- Padding(0, 0, 0, 10)
        txtWord.Font <- new Font("Segoe UI", 10.0f)
        txtWord.PlaceholderText <- "Enter a word"

        lblDefinition.AutoSize <- true
        lblDefinition.Margin <- Padding(0, 0, 0, 4)
        lblDefinition.Text <- "Definition"
        lblDefinition.ForeColor <- Color.FromArgb(35, 48, 70)
        lblDefinition.Font <- new Font("Segoe UI", 9.5f, FontStyle.Bold)

        txtDefinition.Dock <- DockStyle.Fill
        txtDefinition.Margin <- Padding(0, 0, 0, 10)
        txtDefinition.Multiline <- true
        txtDefinition.ScrollBars <- ScrollBars.Vertical
        txtDefinition.Font <- new Font("Segoe UI", 10.0f)
        txtDefinition.PlaceholderText <- "Enter the definition"

        tblActions.Dock <- DockStyle.Fill
        tblActions.Margin <- Padding(0, 0, 0, 8)
        tblActions.ColumnCount <- 2
        tblActions.RowCount <- 2
        tblActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0f)) |> ignore
        tblActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0f)) |> ignore
        tblActions.RowStyles.Add(new RowStyle(SizeType.Percent, 50.0f)) |> ignore
        tblActions.RowStyles.Add(new RowStyle(SizeType.Percent, 50.0f)) |> ignore

        btnAdd.Dock <- DockStyle.Fill
        btnAdd.Margin <- Padding(0, 0, 6, 4)
        btnAdd.Text <- "Add"
        btnAdd.FlatStyle <- FlatStyle.Flat
        btnAdd.FlatAppearance.BorderSize <- 0
        btnAdd.BackColor <- Color.FromArgb(42, 140, 88)
        btnAdd.ForeColor <- Color.White
        btnAdd.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)

        btnUpdate.Dock <- DockStyle.Fill
        btnUpdate.Margin <- Padding(6, 0, 0, 4)
        btnUpdate.Text <- "Update"
        btnUpdate.FlatStyle <- FlatStyle.Flat
        btnUpdate.FlatAppearance.BorderSize <- 0
        btnUpdate.BackColor <- Color.FromArgb(42, 92, 170)
        btnUpdate.ForeColor <- Color.White
        btnUpdate.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)

        btnDelete.Dock <- DockStyle.Fill
        btnDelete.Margin <- Padding(0, 4, 6, 0)
        btnDelete.Text <- "Delete"
        btnDelete.FlatStyle <- FlatStyle.Flat
        btnDelete.FlatAppearance.BorderSize <- 0
        btnDelete.BackColor <- Color.FromArgb(190, 62, 62)
        btnDelete.ForeColor <- Color.White
        btnDelete.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)

        btnClear.Dock <- DockStyle.Fill
        btnClear.Margin <- Padding(6, 4, 0, 0)
        btnClear.Text <- "Clear"
        btnClear.FlatStyle <- FlatStyle.Flat
        btnClear.FlatAppearance.BorderSize <- 0
        btnClear.BackColor <- Color.FromArgb(220, 226, 235)
        btnClear.ForeColor <- Color.FromArgb(35, 48, 70)
        btnClear.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)

        tblActions.Controls.Add(btnAdd, 0, 0)
        tblActions.Controls.Add(btnUpdate, 1, 0)
        tblActions.Controls.Add(btnDelete, 0, 1)
        tblActions.Controls.Add(btnClear, 1, 1)

        grpFile.Dock <- DockStyle.Fill
        grpFile.AutoSize <- true
        grpFile.AutoSizeMode <- AutoSizeMode.GrowAndShrink
        grpFile.Margin <- Padding(0, 4, 0, 0)
        grpFile.Padding <- Padding(10, 8, 10, 10)
        grpFile.Text <- "Dictionary File"
        grpFile.ForeColor <- Color.FromArgb(35, 48, 70)
        grpFile.Font <- new Font("Segoe UI", 9.5f, FontStyle.Bold)

        tblFileButtons.Dock <- DockStyle.Top
        tblFileButtons.AutoSize <- true
        tblFileButtons.AutoSizeMode <- AutoSizeMode.GrowAndShrink
        tblFileButtons.ColumnCount <- 1
        tblFileButtons.RowCount <- 3
        tblFileButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
        tblFileButtons.RowStyles.Add(new RowStyle(SizeType.Absolute, 36.0f)) |> ignore
        tblFileButtons.RowStyles.Add(new RowStyle(SizeType.Absolute, 36.0f)) |> ignore
        tblFileButtons.RowStyles.Add(new RowStyle(SizeType.Absolute, 30.0f)) |> ignore

        btnSaveJson.Dock <- DockStyle.Fill
        btnSaveJson.Margin <- Padding(0, 0, 0, 6)
        btnSaveJson.Text <- "Save JSON"
        btnSaveJson.FlatStyle <- FlatStyle.Flat
        btnSaveJson.FlatAppearance.BorderSize <- 0
        btnSaveJson.BackColor <- Color.FromArgb(42, 92, 170)
        btnSaveJson.ForeColor <- Color.White
        btnSaveJson.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)

        btnLoadJson.Dock <- DockStyle.Fill
        btnLoadJson.Margin <- Padding(0, 0, 0, 6)
        btnLoadJson.Text <- "Load JSON"
        btnLoadJson.FlatStyle <- FlatStyle.Flat
        btnLoadJson.FlatAppearance.BorderSize <- 0
        btnLoadJson.BackColor <- Color.FromArgb(76, 122, 190)
        btnLoadJson.ForeColor <- Color.White
        btnLoadJson.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)

        btnSampleData.Dock <- DockStyle.Fill
        btnSampleData.Margin <- Padding(0)
        btnSampleData.Text <- "Load Sample Data"
        btnSampleData.FlatStyle <- FlatStyle.Flat
        btnSampleData.FlatAppearance.BorderSize <- 0
        btnSampleData.BackColor <- Color.FromArgb(220, 226, 235)
        btnSampleData.ForeColor <- Color.FromArgb(35, 48, 70)
        btnSampleData.Font <- new Font("Segoe UI", 8.5f, FontStyle.Bold)

        tblFileButtons.Controls.Add(btnSaveJson, 0, 0)
        tblFileButtons.Controls.Add(btnLoadJson, 0, 1)
        tblFileButtons.Controls.Add(btnSampleData, 0, 2)
        grpFile.Controls.Add(tblFileButtons)

        tblRight.Controls.Add(lblWord, 0, 0)
        tblRight.Controls.Add(txtWord, 0, 1)
        tblRight.Controls.Add(lblDefinition, 0, 2)
        tblRight.Controls.Add(txtDefinition, 0, 3)
        tblRight.Controls.Add(tblActions, 0, 4)
        tblRight.Controls.Add(grpFile, 0, 5)
        pnlRight.Controls.Add(tblRight)

        splitMain.Panel2.Controls.Add(pnlRight)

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

        gridWords.SelectionChanged.Add(fun _ ->
            if gridWords.SelectedRows.Count > 0 then
                let selectedRow = gridWords.SelectedRows.[0]

                if not (isNull selectedRow) then
                    let wordValue = selectedRow.Cells.["ColWord"].Value
                    let definitionValue = selectedRow.Cells.["ColDef"].Value

                    txtWord.Text <-
                        if isNull wordValue then "" else string wordValue

                    txtDefinition.Text <-
                        if isNull definitionValue then "" else string definitionValue)

        let allEntriesSorted () =
            DictionaryCore.searchWords "" currentDictionary

        let performSearch () =
            let matches =
                DictionaryCore.searchWords txtSearch.Text currentDictionary

            refreshGrid matches
            setStatus (sprintf "%d matching word(s) found." matches.Length) false

        txtSearch.TextChanged.Add(fun _ -> performSearch ())
        txtSearch.KeyDown.Add(fun e ->
            if e.KeyCode = Keys.Enter then
                e.SuppressKeyPress <- true
                performSearch ())
        btnSearch.Click.Add(fun _ -> performSearch ())

        btnResetSearch.Click.Add(fun _ ->
            if not (String.IsNullOrEmpty txtSearch.Text) then
                txtSearch.Clear()
            else
                refreshGrid (allEntriesSorted ())

            setStatus "Search reset. Showing all entries." false)

        btnClear.Click.Add(fun _ ->
            clearInputs ()
            setStatus "Inputs cleared." false)

        // Member 7: CRUD & JSON Event Handlers

        btnAdd.Click.Add(fun _ ->
            let result =
                DictionaryCore.addWord txtWord.Text txtDefinition.Text currentDictionary

            match result with
            | Ok newDict ->
                currentDictionary <- newDict
                performSearch ()
                clearInputs ()
                setStatus "Word added successfully." false
                MessageBox.Show("The word was added successfully.", "Add word", MessageBoxButtons.OK, MessageBoxIcon.Information)
                |> ignore
            | Error err ->
                setStatus err true
                MessageBox.Show(err, "Could not add word", MessageBoxButtons.OK, MessageBoxIcon.Error)
                |> ignore)

        btnUpdate.Click.Add(fun _ ->
            let result =
                DictionaryCore.updateWord txtWord.Text txtDefinition.Text currentDictionary

            match result with
            | Ok newDict ->
                currentDictionary <- newDict
                performSearch ()
                clearInputs ()
                setStatus "Word updated successfully." false
                MessageBox.Show("The word was updated successfully.", "Update word", MessageBoxButtons.OK, MessageBoxIcon.Information)
                |> ignore
            | Error err ->
                setStatus err true
                MessageBox.Show(err, "Could not update word", MessageBoxButtons.OK, MessageBoxIcon.Error)
                |> ignore)

        btnDelete.Click.Add(fun _ ->
            let word = txtWord.Text.Trim()

            if not (String.IsNullOrWhiteSpace word) then
                let answer =
                    MessageBox.Show(
                        sprintf "Are you sure you want to delete '%s'?" word,
                        "Confirm deletion",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    )

                if answer = DialogResult.Yes then
                    match DictionaryCore.deleteWord word currentDictionary with
                    | Ok newDict ->
                        currentDictionary <- newDict
                        performSearch ()
                        clearInputs ()
                        setStatus (sprintf "'%s' was deleted." word) false
                        MessageBox.Show("The word was deleted successfully.", "Delete word", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        |> ignore
                    | Error err ->
                        setStatus err true
                        MessageBox.Show(err, "Could not delete word", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        |> ignore
            else
                let err = "Select or enter a word to delete."
                setStatus err true
                MessageBox.Show(err, "Could not delete word", MessageBoxButtons.OK, MessageBoxIcon.Error)
                |> ignore)

        btnSaveJson.Click.Add(fun _ ->
            use dialog = new SaveFileDialog()
            dialog.Filter <- "JSON Files (*.json)|*.json|All Files (*.*)|*.*"
            dialog.DefaultExt <- "json"
            dialog.AddExtension <- true
            dialog.FileName <- Path.GetFileName(defaultFilePath)

            if dialog.ShowDialog(this) = DialogResult.OK then
                match DictionaryCore.saveToFile dialog.FileName currentDictionary with
                | Ok () ->
                    setStatus (sprintf "Dictionary saved to %s." dialog.FileName) false
                    MessageBox.Show("The dictionary was saved successfully.", "Save dictionary", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    |> ignore
                | Error err ->
                    setStatus err true
                    MessageBox.Show(err, "Could not save dictionary", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    |> ignore)

        btnLoadJson.Click.Add(fun _ ->
            use dialog = new OpenFileDialog()
            dialog.Filter <- "JSON Files (*.json)|*.json|All Files (*.*)|*.*"
            dialog.FileName <- Path.GetFileName(defaultFilePath)

            if dialog.ShowDialog(this) = DialogResult.OK then
                match DictionaryCore.loadFromFile dialog.FileName with
                | Ok loaded ->
                    currentDictionary <- loaded
                    performSearch ()
                    clearInputs ()
                    setStatus (sprintf "Dictionary loaded from %s." dialog.FileName) false
                    MessageBox.Show("The dictionary was loaded successfully.", "Load dictionary", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    |> ignore
                | Error err ->
                    setStatus err true
                    MessageBox.Show(err, "Could not load dictionary", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    |> ignore)

        btnSampleData.Click.Add(fun _ ->
            currentDictionary <- DictionaryCore.sampleDictionary
            performSearch ()
            clearInputs ()
            setStatus "Sample dictionary loaded." false)

        // Initial Data
        refreshGrid (allEntriesSorted ())

        setStatus
            (sprintf "Ready. Data file: %s" (Path.GetFileName(defaultFilePath)))
            false

        // Load the default file when it exists (checking CWD first, then the app directory).
        let startupFilePath =
            if File.Exists(defaultFilePath) then
                Some defaultFilePath
            else
                let appDirPath = Path.Combine(AppContext.BaseDirectory, Path.GetFileName(defaultFilePath))
                if File.Exists(appDirPath) then Some appDirPath else None

        match startupFilePath with
        | Some path ->
            match DictionaryCore.loadFromFile path with
            | Ok loaded when not (Map.isEmpty loaded) ->
                currentDictionary <- loaded
                refreshGrid (allEntriesSorted ())
                setStatus (sprintf "Loaded data from %s." (Path.GetFileName(path))) false
            | Ok _ -> ()
            | Error err ->
                setStatus err true
        | None -> ()

    // Public Members
    member _.CurrentDictionary
        with get () = currentDictionary
        and set value = currentDictionary <- value

    member _.DefaultFilePath = defaultFilePath

    member _.RefreshGrid(items: (string * string) list) =
        refreshGrid items

    member _.SetStatus(msg: string, isError: bool) =
        setStatus msg isError
