namespace DictionaryApp

open System
open System.Windows.Forms

module Program =

    [<STAThread>]
    [<EntryPoint>]
    let main _argv =
        Application.SetHighDpiMode(HighDpiMode.SystemAware) |> ignore
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(false)

        // Launches the main Windows Forms window (implemented in MainForm.fs).
        // Note: Before Member 5 adds MainForm.fs, you can temporarily test startup with:
        // Application.Run(new Form(Text = "Digital Dictionary - Placeholder"))
        Application.Run(new MainForm())
        0
