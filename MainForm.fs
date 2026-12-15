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

    // Right Editor Panel Controls
    let pnlRight = new Panel()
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

        // Right Editor Panel
        pnlRight.Dock <- DockStyle.Fill
        pnlRight.BackColor <- Color.FromArgb(248, 250, 253)
        pnlRight.Padding <- Padding(18)

        lblWord.AutoSize <- true
        lblWord.Location <- Point(18, 20)
        lblWord.Text <- "Word"
        lblWord.ForeColor <- Color.FromArgb(35, 48, 70)
        lblWord.Font <- new Font("Segoe UI", 9.5f, FontStyle.Bold)

        txtWord.Location <- Point(18, 45)
        txtWord.Size <- Size(300, 30)
        txtWord.Anchor <- AnchorStyles.Top ||| AnchorStyles.Left ||| AnchorStyles.Right
        txtWord.Font <- new Font("Segoe UI", 10.0f)
        txtWord.PlaceholderText <- "Enter a word"

        lblDefinition.AutoSize <- true
        lblDefinition.Location <- Point(18, 91)
        lblDefinition.Text <- "Definition"
        lblDefinition.ForeColor <- Color.FromArgb(35, 48, 70)
        lblDefinition.Font <- new Font("Segoe UI", 9.5f, FontStyle.Bold)

        txtDefinition.Location <- Point(18, 116)
        txtDefinition.Size <- Size(300, 130)
        txtDefinition.Multiline <- true
        txtDefinition.ScrollBars <- ScrollBars.Vertical
        txtDefinition.Anchor <-
            AnchorStyles.Top ||| AnchorStyles.Left ||| AnchorStyles.Right
        txtDefinition.Font <- new Font("Segoe UI", 10.0f)
        txtDefinition.PlaceholderText <- "Enter the definition"

        btnAdd.Location <- Point(18, 263)
        btnAdd.Size <- Size(142, 36)
        btnAdd.Text <- "Add"
        btnAdd.FlatStyle <- FlatStyle.Flat
        btnAdd.FlatAppearance.BorderSize <- 0
        btnAdd.BackColor <- Color.FromArgb(42, 140, 88)
        btnAdd.ForeColor <- Color.White
        btnAdd.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)
        btnAdd.Anchor <- AnchorStyles.Top ||| AnchorStyles.Left

        btnUpdate.Location <- Point(176, 263)
        btnUpdate.Size <- Size(142, 36)
        btnUpdate.Text <- "Update"
        btnUpdate.FlatStyle <- FlatStyle.Flat
        btnUpdate.FlatAppearance.BorderSize <- 0
        btnUpdate.BackColor <- Color.FromArgb(42, 92, 170)
        btnUpdate.ForeColor <- Color.White
        btnUpdate.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)
        btnUpdate.Anchor <- AnchorStyles.Top ||| AnchorStyles.Right

        btnDelete.Location <- Point(18, 309)
        btnDelete.Size <- Size(142, 36)
        btnDelete.Text <- "Delete"
        btnDelete.FlatStyle <- FlatStyle.Flat
        btnDelete.FlatAppearance.BorderSize <- 0
        btnDelete.BackColor <- Color.FromArgb(190, 62, 62)
        btnDelete.ForeColor <- Color.White
        btnDelete.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)
        btnDelete.Anchor <- AnchorStyles.Top ||| AnchorStyles.Left

        btnClear.Location <- Point(176, 309)
        btnClear.Size <- Size(142, 36)
        btnClear.Text <- "Clear"
        btnClear.FlatStyle <- FlatStyle.Flat
        btnClear.FlatAppearance.BorderSize <- 0
        btnClear.BackColor <- Color.FromArgb(220, 226, 235)
        btnClear.ForeColor <- Color.FromArgb(35, 48, 70)
        btnClear.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)
        btnClear.Anchor <- AnchorStyles.Top ||| AnchorStyles.Right

        grpFile.Location <- Point(18, 367)
        grpFile.Size <- Size(300, 150)
        grpFile.Text <- "Dictionary File"
        grpFile.ForeColor <- Color.FromArgb(35, 48, 70)
        grpFile.Font <- new Font("Segoe UI", 9.5f, FontStyle.Bold)
        grpFile.Anchor <-
            AnchorStyles.Top ||| AnchorStyles.Left ||| AnchorStyles.Right

        btnSaveJson.Location <- Point(14, 27)
        btnSaveJson.Size <- Size(270, 32)
        btnSaveJson.Text <- "Save JSON"
        btnSaveJson.FlatStyle <- FlatStyle.Flat
        btnSaveJson.FlatAppearance.BorderSize <- 0
        btnSaveJson.BackColor <- Color.FromArgb(42, 92, 170)
        btnSaveJson.ForeColor <- Color.White
        btnSaveJson.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)
        btnSaveJson.Anchor <- AnchorStyles.Top ||| AnchorStyles.Left ||| AnchorStyles.Right

        btnLoadJson.Location <- Point(14, 68)
        btnLoadJson.Size <- Size(270, 32)
        btnLoadJson.Text <- "Load JSON"
        btnLoadJson.FlatStyle <- FlatStyle.Flat
        btnLoadJson.FlatAppearance.BorderSize <- 0
        btnLoadJson.BackColor <- Color.FromArgb(76, 122, 190)
        btnLoadJson.ForeColor <- Color.White
        btnLoadJson.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)
        btnLoadJson.Anchor <- AnchorStyles.Top ||| AnchorStyles.Left ||| AnchorStyles.Right

        btnSampleData.Location <- Point(14, 109)
        btnSampleData.Size <- Size(270, 26)
        btnSampleData.Text <- "Load Sample Data"
        btnSampleData.FlatStyle <- FlatStyle.Flat
        btnSampleData.FlatAppearance.BorderSize <- 0
        btnSampleData.BackColor <- Color.FromArgb(220, 226, 235)
        btnSampleData.ForeColor <- Color.FromArgb(35, 48, 70)
        btnSampleData.Font <- new Font("Segoe UI", 8.5f, FontStyle.Bold)
        btnSampleData.Anchor <- AnchorStyles.Top ||| AnchorStyles.Left ||| AnchorStyles.Right

        grpFile.Controls.Add(btnSaveJson)
        grpFile.Controls.Add(btnLoadJson)
        grpFile.Controls.Add(btnSampleData)

        pnlRight.Controls.Add(lblWord)
        pnlRight.Controls.Add(txtWord)
        pnlRight.Controls.Add(lblDefinition)
        pnlRight.Controls.Add(txtDefinition)
        pnlRight.Controls.Add(btnAdd)
        pnlRight.Controls.Add(btnUpdate)
        pnlRight.Controls.Add(btnDelete)
        pnlRight.Controls.Add(btnClear)
        pnlRight.Controls.Add(grpFile)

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

        let performSearch () =
            let matches =
                DictionaryCore.searchWords txtSearch.Text currentDictionary

            refreshGrid matches
            setStatus (sprintf "%d matching word(s) found." matches.Length) false

        txtSearch.TextChanged.Add(fun _ -> performSearch ())
        btnSearch.Click.Add(fun _ -> performSearch ())

        btnResetSearch.Click.Add(fun _ ->
            txtSearch.Clear()
            refreshGrid (currentDictionary |> Map.toList)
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
            refreshGrid (currentDictionary |> Map.toList)
            setStatus "Sample dictionary loaded." false)

        // Load the default file when it exists. An empty file result leaves sample data intact.
        if File.Exists(defaultFilePath) then
            match DictionaryCore.loadFromFile defaultFilePath with
            | Ok loaded when not (Map.isEmpty loaded) ->
                currentDictionary <- loaded
                refreshGrid (currentDictionary |> Map.toList)
                setStatus (sprintf "Loaded data from %s." (Path.GetFileName(defaultFilePath))) false
            | Ok _ -> ()
            | Error err ->
                setStatus err true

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
